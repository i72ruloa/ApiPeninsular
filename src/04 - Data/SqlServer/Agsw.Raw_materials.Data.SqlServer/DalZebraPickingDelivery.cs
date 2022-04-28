/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TWCore;
using TWCore.Data;
using Agsw.RawMaterials.Data.Entities;
using Agsw.RawMaterials.Data.Interfaces;

namespace Agsw.RawMaterials.Data.SqlServer
{
	public class DalZebraPickingDelivery : RawMaterialsDbDal, IDalZebraPickingDelivery
	{
		#region Sync Methods
		public IEnumerable<ZebraPickingDelivery> GetAll()
			=> Data.SelectElements("sp_zebra_pickings_deliveries_GetAll", FillEntity);

		public IEnumerable<ZebraPickingDelivery> GetByIdPicking(Guid idPicking)
			=> Data.SelectElements("sp_zebra_pickings_deliveries_GetByIdPicking", new { IdPicking = idPicking }, FillEntity);

		public ZebraPickingDelivery GetById(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix, int ponr, string itno, string whlo, string whsl, string bono)
			=> Data.SelectElement("sp_zebra_pickings_deliveries_GetById", new { IdPicking = idPicking, Cono = cono, Divi = divi, Cuno =  cuno, Orno =  orno, Dlix = dlix, Ponr = ponr, Itno = itno, Whlo = whlo, Whsl =  whsl, Bono =  bono }, FillEntity);

		public ZebraPickingDelivery GetByDelivery(int cono, string divi, int cuno, string orno, int dlix)
		    => Data.SelectElement("sp_zebra_pickings_deliveries_GetByDelivery", new { Cono = cono, Divi = divi, Cuno = cuno, Orno = orno, Dlix = dlix }, FillEntity);

		public int Insert(ZebraPickingDelivery entity)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_deliveries_Ins", GetParameters(entity));

		public int Update(ZebraPickingDelivery entity)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_deliveries_Upd", GetParameters(entity));

		public int Delete(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix, int ponr, string itno, string whlo, string whsl, string bono)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_deliveries_Del", new { IdPicking = idPicking, Cono = cono, Divi = divi, Cuno = cuno, Orno = orno, Dlix = dlix, Ponr = ponr, Itno = itno, Whlo = whlo, Whsl = whsl, Bono = bono });

		public int DeleteByPickingDelivery(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix)
			=> Data.ExecuteNonQuery("sp_zebra_pickings_deliveries_DelByPickingDelivery", new { IdPicking = idPicking, Cono = cono, Divi = divi, Cuno = cuno, Orno = orno, Dlix = dlix });
		#endregion

		#region Async Methods
		public Task<IEnumerable<ZebraPickingDelivery>> GetAllAsync()
			=> DataAsync.SelectElementsAsync("sp_zebra_pickings_deliveries_GetAll", FillEntity);

		public Task<IEnumerable<ZebraPickingDelivery>> GetByIdPickingAsync(Guid idPicking)
			=> DataAsync.SelectElementsAsync("sp_zebra_pickings_deliveries_GetByIdPicking", new { IdPicking = idPicking }, FillEntity);

		public Task<ZebraPickingDelivery> GetByIdAsync(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix, int ponr, string itno, string whlo, string whsl, string bono)
			=> DataAsync.SelectElementAsync("sp_zebra_pickings_deliveries_GetById", new { IdPicking = idPicking, Cono = cono, Divi = divi, Cuno = cuno, Orno = orno, Dlix = dlix, Ponr = ponr, Itno = itno, Whlo = whlo, Whsl = whsl, Bono = bono }, FillEntity);

		public Task<ZebraPickingDelivery> GetByDeliveryAsync(int cono, string divi, int cuno, string orno, int dlix)
			=> DataAsync.SelectElementAsync("sp_zebra_pickings_deliveries_GetByDelivery", new { Cono = cono, Divi = divi, Cuno = cuno, Orno = orno, Dlix = dlix }, FillEntity);

		public Task<int> InsertAsync(ZebraPickingDelivery entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_deliveries_Ins", GetParameters(entity));

		public Task<int> UpdateAsync(ZebraPickingDelivery entity)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_deliveries_Upd", GetParameters(entity));

		public Task<int> DeleteAsync(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix, int ponr, string itno, string whlo, string whsl, string bono)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_deliveries_Del", new { IdPicking = idPicking, Cono = cono, Divi = divi, Cuno = cuno, Orno = orno, Dlix = dlix, Ponr = ponr, Itno = itno, Whlo = whlo, Whsl = whsl, Bono = bono });

		public Task<int> DeleteByPickingDeliveryAsync(Guid idPicking, int cono, string divi, int cuno, string orno, int dlix)
			=> DataAsync.ExecuteNonQueryAsync("sp_zebra_pickings_deliveries_DelByPickingDelivery", new { IdPicking = idPicking, Cono = cono, Divi = divi, Cuno = cuno, Orno = orno, Dlix = dlix });
		#endregion

		#region Private Methods
		private static ZebraPickingDelivery FillEntity(EntityBinder binder, object[] rowValues)
		{
			var ZebraPickingTicket = binder.Bind<ZebraPickingDelivery>(rowValues);
			ZebraPickingTicket.Picking = binder.Bind<ZebraPicking>(rowValues, "zebra_pickings_%");
			return ZebraPickingTicket;
		}
		private static Dictionary<string, object> GetParameters(ZebraPickingDelivery entity)
		{
			Ensure.ArgumentNotNull(entity, "The entity can't be null");

			var param = new Dictionary<string, object>
			{
				["@IdPicking"] = entity.Picking.Id,
				["@Cono"] = entity.Cono,
				["@Divi"] = entity.Divi,
				["@Cuno"] = entity.Cuno,
				["@Orno"] = entity.Orno,
				["@Dlix"] = entity.Dlix,
				["@Ponr"] = entity.Ponr,
				["@Itno"] = entity.Itno,
				["@Whlo"] = entity.Whlo,
				["@Whsl"] = entity.Whsl,
				["@Bano"] = entity.Bano,
				["@Bref"] = entity.Bref,
				["@Trqt"] = entity.Trqt,
				["@ReportTimestamp"] = entity.ReportTimestamp,
				["@ReportWeight"] = entity.ReportWeight
			};

			return param;
		}
		#endregion
	}
}
