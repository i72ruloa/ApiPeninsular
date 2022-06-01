/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TWCore;
using TWCore.Diagnostics.Log;
using Agsw.Peninsular.Models.Enums;
using Agsw.Peninsular.Models;
using Agsw.Peninsular.Data.Interfaces.REQ;
using Agsw.Peninsular.Models.Requirements;
// ReSharper disable UnusedMember.Global

namespace Agsw.Peninsular.Business.Requirements
{
	/// <inheritdoc />
	/// <summary>
	/// Business Lists
	/// </summary>
	public class Lists
	{
		#region Field
		private readonly IDalList _dalList = Core.Injector.New<IDalList>();
		private readonly IDalListValue _dalListValue = Core.Injector.New<IDalListValue>();
		#endregion

		#region Lists
		/// <inheritdoc />
		/// <summary>
		/// List Get All
		/// </summary>
		public async Task<ListGetAllRS> ListGetAllAsync(ListGetAllRQ listGetAllRQ)
		{
			var listGetAllRS = new ListGetAllRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Lists = new List<List>()
			};

			using (var watch = Watch.Create("List Get All request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					foreach (var list in await _dalList.GetAllAsync().ConfigureAwait(false))
					{
						listGetAllRS.Lists.Add(new List
						{
							ListId = list.ListId,
							Description = list.Description
						});
					}
					#endregion

					listGetAllRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					listGetAllRS.Status = ResponseStatus.Error;
					listGetAllRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					listGetAllRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return listGetAllRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// List Get By Id
		/// </summary>
		public async Task<ListGetByIdRS> ListGetByIdAsync(ListGetByIdRQ listGetByIdRQ)
		{
			var listGetByIdRS = new ListGetByIdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("List Get by Id request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					var list = await _dalList.GetByListIdAsync(listGetByIdRQ.ListId).ConfigureAwait(false);
					if (list == null)
					{
						listGetByIdRS.Status = ResponseStatus.Error;
						listGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The list {listGetByIdRQ.ListId} does not exist." });
						Core.Log.Warning($"The list {listGetByIdRQ.ListId} does not exist.");
						return listGetByIdRS;
					}

					listGetByIdRS.List = new List
					{
						ListId = list.ListId,
						Description = list.Description
					};
					#endregion

					listGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					listGetByIdRS.Status = ResponseStatus.Error;
					listGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					listGetByIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return listGetByIdRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// List Add
		/// </summary>
		public async Task<ListAddRS> ListNewAsync(ListAddRQ listAddRQ)
		{
			var listAddRS = new ListAddRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("List New request process", LogLevel.Stats))
			{
				try
				{
					var list = new Agsw.Peninsular.Data.Entities.REQ.List
					{
						ListId = Factory.NewGuid(true),
						Description = listAddRQ.Description
					};
					var ret = await _dalList.InsertAsync(list, "SYSTEM").ConfigureAwait(false);
					if (ret == 0)
					{
						listAddRS.Status = ResponseStatus.Error;
						listAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error creating the list." });
						Core.Log.Warning($"Error creating the list.");
						return listAddRS;
					}

					listAddRS.ListId = list.ListId;
					listAddRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					listAddRS.Status = ResponseStatus.Error;
					listAddRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					listAddRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return listAddRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// List Upd
		/// </summary>
		public async Task<ListUpdRS> ListUpdAsync(ListUpdRQ listUpdRQ)
		{
			var listUpdRS = new ListUpdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("List Upd request process", LogLevel.Stats))
			{
				try
				{
					var list = await _dalList.GetByListIdAsync(listUpdRQ.ListId).ConfigureAwait(false);
					if (list == null)
					{
						listUpdRS.Status = ResponseStatus.Error;
						listUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The list {listUpdRQ.ListId} does not exist." });
						Core.Log.Warning($"The list {listUpdRQ.ListId} does not exist.");
						return listUpdRS;
					}

					list.Description = listUpdRQ.Description;
					var ret = await _dalList.UpdateAsync(list, "SYSTEM").ConfigureAwait(false);
					if (ret == 0)
					{
						listUpdRS.Status = ResponseStatus.Error;
						listUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error updating the list {listUpdRQ.ListId}." });
						Core.Log.Warning($"Error updating the list {listUpdRQ.ListId}.");
						return listUpdRS;
					}

					listUpdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					listUpdRS.Status = ResponseStatus.Error;
					listUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					listUpdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return listUpdRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// List Del
		/// </summary>
		public async Task<ListDelRS> ListDelAsync(ListDelRQ listDelRQ)
		{
			var listDelRS = new ListDelRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("List Del request process", LogLevel.Stats))
			{
				try
				{
					var ret = await _dalList.DeleteAsync(listDelRQ.ListId).ConfigureAwait(false);
					if (ret == 0)
					{
						listDelRS.Status = ResponseStatus.Error;
						listDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error deleting the list {listDelRQ.ListId}." });
						Core.Log.Warning($"Error deleting the list {listDelRQ.ListId}.");
						return listDelRS;
					}

					listDelRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					listDelRS.Status = ResponseStatus.Error;
					listDelRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					listDelRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return listDelRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// List Value Get By Id
		/// </summary>
		public async Task<ListValueGetByIdRS> ListValueGetByIdAsync(ListValueGetByIdRQ listValueGetByIdRQ)
		{
			var listValueGetByIdRS = new ListValueGetByIdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>(),
				Values = new List<ListValue>()
			};

			using (var watch = Watch.Create("List Value Get by Id request process", LogLevel.Stats))
			{
				try
				{
					#region Mapping fields
					var list = await _dalList.GetByListIdAsync(listValueGetByIdRQ.ListId).ConfigureAwait(false);
					if (list == null)
					{
						listValueGetByIdRS.Status = ResponseStatus.Error;
						listValueGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The list {listValueGetByIdRQ.ListId} does not exist." });
						Core.Log.Warning($"The list {listValueGetByIdRQ.ListId} does not exist.");
						return listValueGetByIdRS;
					}

					foreach (var value in await _dalListValue.GetByListIdAsync(list.ListId).ConfigureAwait(false))
					{
						listValueGetByIdRS.Values.Add(new ListValue
						{
							ValueId = value.ValueId,
							Sequence = value.Sequence,
							Reference = value.Reference,
							Description = value.Description
						});
					}
					#endregion

					listValueGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					listValueGetByIdRS.Status = ResponseStatus.Error;
					listValueGetByIdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					listValueGetByIdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return listValueGetByIdRS;
		}

		/// <inheritdoc />
		/// <summary>
		/// List Value Upd
		/// </summary>
		public async Task<ListValueUpdRS> ListValueUpdAsync(ListValueUpdRQ listValueUpdRQ)
		{
			var listValueUpdRS = new ListValueUpdRS
			{
				Status = ResponseStatus.Success,
				ResponseTime = 0,
				Messages = new List<Message>()
			};

			using (var watch = Watch.Create("List Value Upd request process", LogLevel.Stats))
			{
				try
				{
					var list = await _dalList.GetByListIdAsync(listValueUpdRQ.ListId).ConfigureAwait(false);
					if (list == null)
					{
						listValueUpdRS.Status = ResponseStatus.Error;
						listValueUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"The list {listValueUpdRQ.ListId} does not exist." });
						Core.Log.Warning($"The list {listValueUpdRQ.ListId} does not exist.");
						return listValueUpdRS;
					}

					await _dalListValue.DeleteByListIdAsync(list.ListId).ConfigureAwait(false);
					var sequence = 0;
					foreach (var value in listValueUpdRQ.Values)
					{
						var ret = await _dalListValue.InsertAsync(new Agsw.Peninsular.Data.Entities.REQ.ListValue
						{
							ValueId = Factory.NewGuid(true),
							Sequence = sequence++,
							Reference = value.Reference,
							Description = value.Description,
							List = list
						}, "SYSTEM").ConfigureAwait(false);
						if (ret == 0)
						{
							listValueUpdRS.Status = ResponseStatus.Error;
							listValueUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = $"Error when creating the list values {listValueUpdRQ.ListId}." });
							Core.Log.Warning($"Error when creating the list values {listValueUpdRQ.ListId}.");
							return listValueUpdRS;
						}
					}

					listValueUpdRS.Messages.Add(new Message { Category = MessageCategory.Information, Text = "Successful transaction" });
				}
				catch (Exception ex)
				{
					listValueUpdRS.Status = ResponseStatus.Error;
					listValueUpdRS.Messages.Add(new Message { Category = MessageCategory.Error, Text = ex.Message });
					Core.Log.Write(ex);
				}
				finally
				{
					listValueUpdRS.ResponseTime = watch.GlobalElapsedMilliseconds;
					watch.Tap("Response Time");
				}
			}

			return listValueUpdRS;
		}
		#endregion
	}
}
