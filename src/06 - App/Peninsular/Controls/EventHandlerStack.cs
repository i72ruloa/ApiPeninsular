/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace Peninsular.Controls
{
	/// <summary>
	/// Stack for multiple EventHandlers on event
	/// </summary>
	public class EventHandlerStack
	{
		#region Private Fields
		/// <summary>
		/// EventHandler stack
		/// </summary>
		Stack<RoutedEventHandler> _eventHandlersStack = null;
		/// <summary>
		/// EventHandler internal delegate
		/// </summary>
		public RoutedEventHandler EventHandlerDelegate = null;
		/// <summary>
		/// The sync lock.
		/// </summary>
		protected object SyncLock = new object();
		#endregion

		#region Properties
		/// <summary>
		/// Use Bubbling in the stack
		/// </summary>
		public bool UseBubbling { get; set; }
		#endregion

		#region Constructor
		/// <summary>
		/// Stack for multiple EventHandlers on event
		/// </summary>
		public EventHandlerStack()
		{
			_eventHandlersStack = new Stack<RoutedEventHandler>();
			UseBubbling = false;
			EventHandlerDelegate = new RoutedEventHandler(CallEventHandler);
		}
		#endregion

		#region Private Methods
		/// <summary>
		/// Internal method for the internal event handler
		/// </summary>
		private void CallEventHandler(object sender, RoutedEventArgs e)
		{
			lock (SyncLock)
			{
				if (_eventHandlersStack.Any())
				{
					//if (!UseBubbling)
					_eventHandlersStack.Peek().Invoke(sender, e);
					//else
					//    _eventHandlersStack.Each(item => item.Invoke(sender, e));
				}
			}
		}
		#endregion

		#region Public Methods
		/// <summary>
		/// Register new RoutedEventHandler in the stack
		/// </summary>
		/// <param name="handler">RoutedEventHandler</param>
		public void RegisterHandler(RoutedEventHandler handler)
		{
			lock (SyncLock)
				_eventHandlersStack.Push(handler);
		}
		/// <summary>
		/// Deregister an RoutedEventHadler of the stack
		/// </summary>
		/// <param name="handler">RoutedEventHandler</param>
		public void DeRegisterHandler(RoutedEventHandler handler)
		{
			lock (SyncLock)
			{
				var nStack = _eventHandlersStack.Where(item => item != handler);
				if (nStack != null && nStack.Any())
					_eventHandlersStack = new Stack<RoutedEventHandler>(nStack.Reverse());
			}
		}
		/// <summary>
		/// Pop RoutedEventHandler from the stack
		/// </summary>
		/// <returns>RoutedEventHandler</returns>
		public RoutedEventHandler PopHandler()
		{
			lock (SyncLock)
				return _eventHandlersStack.Pop();
		}
		#endregion
	}

	/// <summary>
	/// Stack for multiple RoutedEventHandlers on event
	/// </summary>
	/// <typeparam name="T">Type of RoutedEventHandler</typeparam>
	public class EventHandlerStack<T>
	{
		#region Private Fields
		/// <summary>
		/// EventHandler stack
		/// </summary>
		Stack<EventHandler<T>> _eventHandlersStack = null;
		/// <summary>
		/// EventHandler internal delegate
		/// </summary>
		public EventHandler<T> EventHandlerDelegate = null;
		/// <summary>
		/// The sync lock.
		/// </summary>
		protected object SyncLock = new object();
		#endregion

		#region Properties
		/// <summary>
		/// Use Bubbling in the stack
		/// </summary>
		public bool UseBubbling { get; set; }
		#endregion

		#region Constructor
		/// <summary>
		/// Stack for multiple EventHandlers on event
		/// </summary>
		public EventHandlerStack()
		{
			_eventHandlersStack = new Stack<EventHandler<T>>();
			UseBubbling = false;
			EventHandlerDelegate = new EventHandler<T>(CallEventHandler);
		}
		#endregion

		#region Private Methods
		/// <summary>
		/// Internal method for the internal event handler
		/// </summary>
		private void CallEventHandler(object sender, T e)
		{
			lock (SyncLock)
			{
				if (_eventHandlersStack.Any())
				{
					//if (!UseBubbling)
					_eventHandlersStack.Peek().Invoke(sender, e);
					//else
					//    _eventHandlersStack.Each(item => item.Invoke(sender, e));
				}
			}
		}
		#endregion

		#region Public Methods
		/// <summary>
		/// Register new EventHandler in the stack
		/// </summary>
		/// <param name="handler">EventHandler</param>
		public void RegisterHandler(EventHandler<T> handler)
		{
			lock (SyncLock)
				_eventHandlersStack.Push(handler);
		}
		/// <summary>
		/// Deregister an EventHadler of the stack
		/// </summary>
		/// <param name="handler">EventHandler</param>
		public void DeRegisterHandler(EventHandler<T> handler)
		{
			lock (SyncLock)
			{
				var nStack = _eventHandlersStack.Where(item => item != handler);
				if (nStack != null && nStack.Any())
					_eventHandlersStack = new Stack<EventHandler<T>>(nStack.Reverse());
			}
		}
		/// <summary>
		/// Pop EventHandler from the stack
		/// </summary>
		/// <returns>EventHandler</returns>
		public EventHandler<T> PopHandler()
		{
			lock (SyncLock)
				return _eventHandlersStack.Pop();
		}
		#endregion
	}
}
