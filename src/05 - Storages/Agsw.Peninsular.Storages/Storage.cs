/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using TWCore;
using TWCore.Triggers;
using TWCore.Diagnostics.Status;
using Agsw.Peninsular.Storages.Groups;
using Agsw.Peninsular.Data.Interfaces;

namespace Agsw.Peninsular.Storages
{
	[StatusName("Env Storage")]
	public class Storage : IStorage
	{
		private readonly UpdatableObject<IUpdGroupTimeOfDay> _updatableGroupTimeOfDay;

		private readonly IDalStorage _dalStorage = Core.Injector.New<IDalStorage>();
		private int _version;

		#region Properties
		public IUpdGroupTimeOfDay GroupTimeOfDay => _updatableGroupTimeOfDay.Instance;
		#endregion

		#region .ctor
		public Storage()
		{
			_updatableGroupTimeOfDay = new UpdatableObject<IUpdGroupTimeOfDay>();
			_updatableGroupTimeOfDay.OnException += (s, e) => Core.Log.Write(e.Exception);
			_updatableGroupTimeOfDay.AfterUpdate += (s, e) => Core.Log.InfoDetail("Updatable Instance (Storage QueryAnalyzer): Time Group Updated! ({0} ms)", e.Elapsed);
			_updatableGroupTimeOfDay.SetInstanceLoader(() =>
			{
				var group = new UpdGroupTimeOfDay();
				group.Load();
				return group;
			});
			_updatableGroupTimeOfDay.Load();

			//_updatableGroupTimeOfDay.AddTrigger(new TimeOfDayTrigger(TimeSpan.FromMinutes(1)));

			var storage = _dalStorage.Get();
			if (storage != null && _version != storage.Version)
				_version = storage.Version;

			var trigger = new UpdateEventTrigger("STORAGE");
			trigger.CheckFrequency = TimeSpan.FromMinutes(1);
			trigger.OnEventTriggerCheck += Trigger_OnEventTriggerCheck;
			_updatableGroupTimeOfDay.AddTrigger(trigger);

			Core.Status.AttachChild(_updatableGroupTimeOfDay, this);
		}

		private bool Trigger_OnEventTriggerCheck(string environment, string applicationName, string machineName, string triggerName)
		{
			var storage = _dalStorage.Get();
			if (storage != null && _version != storage.Version)
			{
				_version = storage.Version;
				return true;
			}
			return false;
		}
		#endregion

		#region IDisposable Support
		private bool _disposedValue;
		protected virtual void Dispose(bool disposing)
		{
			if (_disposedValue) return;
			if (disposing)
			{
				GroupTimeOfDay.Dispose();
				_updatableGroupTimeOfDay.Dispose();
			}
			_disposedValue = true;
		}
		public void Dispose()
		{
			Dispose(true);
		}
		#endregion
	}
}
