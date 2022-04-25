/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Linq;

namespace Peninsular.Controls
{
	/// <summary>
	/// Stack for tracking multiple values for a object
	/// </summary>
	/// <typeparam name="T">Value Type</typeparam>
	public class ObjectValueStack<T>
	{
		#region Fields
		/// <summary>
		/// Internal Stack
		/// </summary>
		Stack<ObjectValue<T>> _stack;
		/// <summary>
		/// The sync lock.
		/// </summary>
		protected object SyncLock = new object();
		#endregion

		#region Properties
		/// <summary>
		/// Default Value
		/// </summary>
		public T DefaultValue { get; set; }
		/// <summary>
		/// Action for change value when the stack change
		/// </summary>
		Action<object, T> ChangeValueAction { get; set; }
		#endregion

		#region .ctor
		/// <summary>
		/// Stack for tracking multiple values for a object
		/// </summary>
		/// <param name="changeValueAction">Action for change value when the stack change</param>
		/// <param name="defaultValue">Default Value</param>
		public ObjectValueStack(Action<object, T> changeValueAction, T defaultValue)
		{
			_stack = new Stack<ObjectValue<T>>();
			ChangeValueAction = changeValueAction;
			DefaultValue = defaultValue;
		}
		#endregion

		#region Public Methods
		/// <summary>
		/// Register new object in the stack for tracking
		/// </summary>
		/// <param name="sender">Sender object</param>
		public void RegisterObject(object sender)
		{
			lock (SyncLock)
				RegisterObject(sender, DefaultValue);
		}
		/// <summary>
		/// Register new object-value in the stack for tracking
		/// </summary>
		/// <param name="sender">Sender object</param>
		/// <param name="value">New Value</param>
		public void RegisterObject(object sender, T value)
		{
			lock (SyncLock)
			{
				var oValue = new ObjectValue<T> { Sender = sender, Value = value };
				_stack.Push(oValue);
				ChangeValueAction(oValue.Sender, oValue.Value);
			}
		}
		/// <summary>
		/// Deregister the object from the stack
		/// </summary>
		/// <param name="sender">Sender object</param>
		public void DeRegisterObject(object sender)
		{
			lock (SyncLock)
			{
				if (_stack.Count > 0)
				{
					var oldPeek = _stack.Peek();
					var nStack = _stack.Where(item => item.Sender != sender);
					if (nStack != null && nStack.Count() > 0)
						_stack = new Stack<ObjectValue<T>>(nStack.Reverse());

					if (_stack.Count > 0)
					{
						var newPeek = _stack.Peek();
						if (newPeek != oldPeek)
							ChangeValueAction(newPeek.Sender, newPeek.Value);
					}
					else
						ChangeValueAction(this, DefaultValue);
				}
			}
		}
		/// <summary>
		/// Method to change the value for a object-value item in the stack
		/// </summary>
		/// <param name="sender">Sender object</param>
		/// <param name="value">New Value for this object in the stack</param>
		public void SetValue(object sender, T value)
		{
			lock (SyncLock)
			{
				if (_stack.Count > 0)
				{
					var objValue = _stack.Where(item => item.Sender == sender).FirstOrDefault();
					if (objValue != null)
						objValue.Value = value;

					if (_stack.Peek() == objValue)
						ChangeValueAction(objValue.Sender, objValue.Value);
				}
			}
		}
		/// <summary>
		/// Pop an Object-Value item from the stack and call the Change Value Action
		/// </summary>
		/// <returns>ObjectValue item instance</returns>
		public ObjectValue<T> PopObjectValue()
		{
			lock (SyncLock)
			{
				var pop = _stack.Pop();
				var newPeek = _stack.Peek();
				if (newPeek != null)
					ChangeValueAction(newPeek.Sender, newPeek.Value);
				return pop;
			}
		}
		#endregion

		#region Nested Classes
		/// <summary>
		/// Object and value element to save in the stack
		/// </summary>
		/// <typeparam name="Tinner">Value object</typeparam>
		public class ObjectValue<Tinner>
		{
			/// <summary>
			/// Object sender
			/// </summary>
			public object Sender { get; set; }
			/// <summary>
			/// Object value
			/// </summary>
			public Tinner Value { get; set; }
		}
		#endregion
	}
}
