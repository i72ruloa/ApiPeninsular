/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using TWCore;
using TWCore.Cache.Client;
using TWCore.Messaging;
using TWCore.Messaging.Client;
using TWCore.Messaging.Server;
using TWCore.Services;
using TWCore.Threading;
// ReSharper disable UnusedParameter.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable NotResolvedInText
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable MemberCanBePrivate.Global

namespace Agsw.Peninsular.Api.Common.Server.Controllers
{
	/// <summary>
	/// Api Controller container
	/// </summary>
	internal class ApiControllerContainer
	{
		internal static readonly ConcurrentDictionary<string, ApiQueueServerListener> QueueListenerDictionary = new ConcurrentDictionary<string, ApiQueueServerListener>();
		internal static readonly ConcurrentDictionary<string, CacheClientPoolAsync> CacheClientDictionary = new ConcurrentDictionary<string, CacheClientPoolAsync>();

		#region Nested Class
		internal sealed class RequestProcess
		{
			public readonly object Request;
			public readonly DateTime Date;
			public readonly AsyncManualResetEvent ResponseEvent;
			public object Response;

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public RequestProcess(object request)
			{
				Request = request;
				Date = Core.Now;
				ResponseEvent = new AsyncManualResetEvent();
			}
		}
		internal class ApiQueueServerListener : IDisposable
		{
			private readonly ConcurrentDictionary<Guid, RequestProcess> _requestCollection;
			private readonly IMQueueServer _queueServer;
			public AsyncEvent<EventArgs<ResponseMessage>> OnResponseReceived;

			#region .ctor
			public ApiQueueServerListener(string queueName)
			{
				_requestCollection = new ConcurrentDictionary<Guid, RequestProcess>();
				_queueServer = Core.Services.GetQueueServer(queueName, true);
				_queueServer.ResponseReceived += QueueServer_ResponseReceived;
				_queueServer.StartListeners();
				Core.Status.AttachChild(_queueServer, this);
			}
			#endregion

			#region Private Methods
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private async Task QueueServer_ResponseReceived(object sender, TWCore.Messaging.Server.ResponseReceivedEventArgs e)
			{
				var strCorrelationId = e.Message.CorrelationId.ToString();
				Core.Log.InfoBasicGroup(strCorrelationId, "Response Message was received.");

				var body = e.Message.Body?.GetValue();
				if (body == null)
				{
					Core.Log.ErrorGroup(strCorrelationId, "The response body is null.");
				}
				else if (OnResponseReceived != null)
				{
					Core.Log.InfoBasicGroup(strCorrelationId, "Saving response to cache.");
					try
					{
						await OnResponseReceived.InvokeAsync(this, new EventArgs<ResponseMessage>(e.Message)).ConfigureAwait(false);
					}
					catch (Exception ex)
					{
						Core.Log.ErrorGroup(ex, strCorrelationId, ex.Message);
					}
				}
				if (_requestCollection.TryGetValue(e.Message.CorrelationId, out var requestProcess))
				{
					requestProcess.Response = body;
					requestProcess.ResponseEvent.Set();
				}
			}
			#endregion

			#region Public Methods
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool AddRequestProcess(Guid correlationId, RequestProcess rqProcess)
				=> _requestCollection.TryAdd(correlationId, rqProcess);
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool RemoveRequestProcess(Guid correlationId)
				=> _requestCollection.TryRemove(correlationId, out _);
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			public bool TryGetValue(Guid correlationId, out RequestProcess value)
				=> _requestCollection.TryGetValue(correlationId, out value);
			#endregion

			#region IDisposable Support
			private bool _disposedValue;
			/// <summary>
			/// Dispose
			/// </summary>
			/// <param name="disposing"></param>
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			protected virtual void Dispose(bool disposing)
			{
				if (_disposedValue) return;
				_requestCollection.Clear();
				_queueServer.StopListeners();
				_queueServer.Dispose();
				_disposedValue = true;
			}
			/// <inheritdoc />
			/// <summary>
			/// Dispose
			/// </summary>
			public void Dispose()
			{
				Dispose(true);
				GC.SuppressFinalize(this);
			}
			#endregion
		}
		#endregion
	}

	/// <inheritdoc />
	/// <summary>
	/// Api Controller container
	/// </summary>
	/// <typeparam name="TRequest">Request type</typeparam>
	/// <typeparam name="TResponse">Response type</typeparam>
	public class ApiControllerContainer<TRequest, TResponse> : IDisposable
		where TRequest : class
		where TResponse : class
	{
		private readonly ApiControllerContainer.ApiQueueServerListener _listener;
		private readonly IMQueueClient _queue;
		private readonly CacheClientPoolAsync _cache;
		private readonly int _waitForResponse;

		/// <summary>
		/// Container Settings
		/// </summary>
		public readonly ApiControllerContainerSettings Settings;

		#region .ctor
		/// <summary>
		/// Api Controller container
		/// </summary>
		/// <param name="settings">Container settings instance</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public ApiControllerContainer(ApiControllerContainerSettings settings)
		{
			Settings = settings;

			if (string.IsNullOrWhiteSpace(settings.QueueName))
				throw new ArgumentNullException("The QueueName is empty.");
			if (string.IsNullOrWhiteSpace(settings.CacheName))
				throw new ArgumentNullException("The CacheName is empty.");

			_queue = Core.Services.GetQueueClient(settings.QueueName);
			Core.Status.AttachChild(_queue, this);
			if (settings.EnableResponse)
			{
				_listener = ApiControllerContainer.QueueListenerDictionary.GetOrAdd(settings.QueueName, name =>
				{
					var qlistener = new ApiControllerContainer.ApiQueueServerListener(name);
					Core.Status.AttachChild(qlistener, this);
					return qlistener;
				});
				_listener.OnResponseReceived += Listener_ResponseReceived;
			}
			if (!string.IsNullOrWhiteSpace(settings.CacheClientGroup))
				_cache = ApiControllerContainer.CacheClientDictionary.GetOrAdd(settings.CacheClientGroup + ">" + settings.CacheName, name => Core.Services.GetCacheClientAsync(settings.CacheName).WaitAndResults());
			else
				_cache = Core.Services.GetCacheClientAsync(settings.CacheName).WaitAndResults();
			Core.Status.AttachChild(_cache, this);
			_waitForResponse = Settings.WaitForResponseTimeoutInSec * 1000;
		}
		/// <summary>
		/// Api Controller destructor
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		~ApiControllerContainer()
		{
			Dispose(false);
		}
		#endregion

		#region Private Methods
		private async Task Listener_ResponseReceived(object sender, EventArgs<ResponseMessage> e)
		{
			var body = e.Item1.Body?.GetValue();
			if (body is TResponse response)
				await _cache.SetAsync(Settings.CachePrefix + "-InternalResponse-" + e.Item1.CorrelationId, response).ConfigureAwait(false);
		}
		#endregion

		#region Sync Request Method
		/// <summary>
		/// Send and Receive the request
		/// </summary>
		/// <param name="request">Request instance</param>
		/// <param name="correlationId">CorrelationId</param>
		/// <param name="watch">Watch item instance</param>
		/// <param name="cancellationToken">Cancellation token</param>
		/// <returns>Task with the response</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public async Task<(bool HasResponse, TResponse Response)> SendAndReceiveAsync(TRequest request, Guid correlationId, Watch.WItem watch, CancellationToken cancellationToken)
		{
			var rqProcess = new ApiControllerContainer.RequestProcess(request);
			if (!_listener.AddRequestProcess(correlationId, rqProcess))
			{
				watch.Tap("There is an active request in process with the same correlationId.");
				return (false, null);
			}

			var cacheTask = _cache.SetAsync(Settings.CachePrefix + "-InternalRequest-" + correlationId, request);
			var queueTask = _queue.SendAsync(request, correlationId);
			await Task.WhenAll(queueTask, cacheTask).ConfigureAwait(false);
			watch.Tap("Request message sent and saved to cache, waiting for engine response.");
			if (!await rqProcess.ResponseEvent.WaitAsync(_waitForResponse, cancellationToken).ConfigureAwait(false))
			{
				if (cancellationToken.IsCancellationRequested)
					watch.Tap("The request was cancelled by the user.");
				else
					watch.Tap("Response from engine never came.");
				_listener.RemoveRequestProcess(correlationId);
				return (false, null);
			}
			_listener.RemoveRequestProcess(correlationId);
			watch.Tap("Response from engine received.");
			return (true, rqProcess.Response as TResponse);
		}
		#endregion

		#region Async Request Methods
		/// <summary>
		/// Send the internal request
		/// </summary>
		/// <param name="request">Request instance</param>
		/// <param name="correlationId">CorrelationId</param>
		/// <param name="watch">Watch item instance</param>
		/// <returns>Task with the result of the send</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Task<bool> SendInternalRequestAsync(TRequest request, Guid correlationId, Watch.WItem watch)
		{
			var rqProcess = new ApiControllerContainer.RequestProcess(request);
			if (!_listener.AddRequestProcess(correlationId, rqProcess))
			{
				watch.Tap("There is an active request in process with the same correlationId.");
				return TaskHelper.CompleteFalse;
			}
			var cacheTask = _cache.SetAsync(Settings.CachePrefix + "-InternalRequest-" + correlationId, request);
			var queueTask = _queue.SendAsync(request, correlationId);
			return Task.WhenAll(queueTask, cacheTask).ContinueWith((allTask, state) =>
			{
				((Watch.WItem)state).Tap("Request message sent and saved to cache.");
				return true;
			}, watch, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		}
		/// <summary>
		/// Gets the request from cache
		/// </summary>
		/// <param name="correlationId">CorrelationId</param>
		/// <returns>Task with the request instance</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public async ValueTask<TRequest> GetInternalRequestAsync(Guid correlationId)
		{
			if (_listener.TryGetValue(correlationId, out var value))
				return value.Request as TRequest;
			var sto = await _cache.GetAsync(Settings.CachePrefix + "-InternalRequest-" + correlationId).ConfigureAwait(false);
			return sto?.Value as TRequest;
		}
		/// <summary>
		/// Gets the request date
		/// </summary>
		/// <param name="correlationId">CorrelationId</param>
		/// <returns>Task with the DateTime of the request if was found</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public async ValueTask<DateTime?> GetInternalRequestDate(Guid correlationId)
		{
			if (_listener.TryGetValue(correlationId, out var value))
				return value.Date;
			return await _cache.GetCreationDateAsync(Settings.CachePrefix + "-InternalRequest-" + correlationId).ConfigureAwait(false);
		}
		/// <summary>
		/// Gets the Response
		/// </summary>
		/// <param name="correlationId">CorrelationId</param>
		/// <returns>Task with the Response instance</returns>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public async Task<TResponse> GetInternalResponseAsync(Guid correlationId)
		{
			if (_listener.TryGetValue(correlationId, out var rqProcess))
			{
				if (rqProcess.ResponseEvent.IsSet)
				{
					_listener.RemoveRequestProcess(correlationId);
					return rqProcess.Response as TResponse;
				}
				if (Settings.EnableResponse)
					return null;
			}
			var sto = await _cache.GetAsync(Settings.CachePrefix + "-InternalResponse-" + correlationId).ConfigureAwait(false);
			return sto?.Value as TResponse;
		}
		#endregion

		#region IDisposable Support
		private bool _disposedValue;
		/// <summary>
		/// Dispose
		/// </summary>
		/// <param name="disposing"></param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected virtual void Dispose(bool disposing)
		{
			if (_disposedValue) return;
			_queue.Dispose();
			_cache.Dispose();
			_disposedValue = true;
		}
		/// <inheritdoc />
		/// <summary>
		/// Dispose
		/// </summary>
		public void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}
		#endregion
	}
}
