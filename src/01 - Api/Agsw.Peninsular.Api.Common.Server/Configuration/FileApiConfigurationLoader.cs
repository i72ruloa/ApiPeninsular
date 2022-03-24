/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using Agsw.Peninsular.Api.Configuration;
using System;
using System.IO;
using System.Runtime.CompilerServices;
using TWCore;
using TWCore.Serialization;
using TWCore.Settings;
using TWCore.Triggers;
// ReSharper disable ConditionIsAlwaysTrueOrFalse
// ReSharper disable AutoPropertyCanBeMadeGetOnly.Local
// ReSharper disable ClassNeverInstantiated.Local

namespace Agsw.Peninsular.Api.Common.Server.Configuration
{
    /// <inheritdoc />
    /// <summary>
    /// File Api Configuration Loader
    /// </summary>
    public class FileApiConfigurationLoader : IApiConfigurationLoader
    {
        private readonly FileSettings _settings;
        private readonly UpdatableObject<ApiConfiguration> _config;
		private Api.Configuration.Environment _currentEnvironment;

        /// <inheritdoc />
        public event EventHandler<EventArgs<ApiConfiguration>> OnConfigurationUpdated;

        #region .ctor
        /// <summary>
        /// File Api Configuration Loader
        /// </summary>
        public FileApiConfigurationLoader()
        {
            _settings = Core.GetSettings<FileSettings>();
			_settings.FilePath = Factory.ResolveLowLowFilePath(_settings.FilePath);
            _config = new UpdatableObject<ApiConfiguration>(LoadConfiguration);
            _config.AddTrigger(new PeriodicTrigger(TimeSpan.FromMinutes(_settings.ReloadInMinutes)));
            _config.BeforeUpdate += (sender, args) => Core.Log.InfoBasic("Updating Api Configuration...");
            _config.AfterUpdate += (sender, args) =>
            {
                if (args.Value.TryGetTarget(out var item) && item != null)
                {
					if (!item.Environments.TryGetValue(Core.EnvironmentName, out _currentEnvironment))
						Core.Log.Error("An Api Environment for {0} was not found.", Core.EnvironmentName);
					else
						Core.Log.InfoBasic("Api Environment for {0} was loaded", Core.EnvironmentName);
					Core.Log.InfoBasic("Api Configuration was updated.");
                    OnConfigurationUpdated?.Invoke(sender, new EventArgs<ApiConfiguration>(item));
                }
            };
            _config.OnException += (sender, args) => Core.Log.Write(args.Exception);
            _config.Load();
            Core.Status.AttachChild(_config, this);
        }
        #endregion

        #region Public
        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ApiConfiguration Get()
            => _config.Instance;

		/// <inheritdoc />
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Api.Configuration.Environment GetEnvironment()
			=> _currentEnvironment;
		#endregion

		#region Private
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
        private ApiConfiguration LoadConfiguration()
        {
            if (string.IsNullOrWhiteSpace(_settings.FilePath)) return null;
            if (!File.Exists(_settings.FilePath)) return null;
            var serializer = SerializerManager.GetByFileName(_settings.FilePath);
            return serializer?.DeserializeFromFile<ApiConfiguration>(_settings.FilePath);
        }
        #endregion

        [SettingsContainer("Api.Configuration")]
        private class FileSettings : SettingsBase
        {
            public string FilePath { get; set; } = "Api.config.xml";
            public int ReloadInMinutes { get; set; } = 5;
        }
    }
}
