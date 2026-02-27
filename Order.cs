using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BD.Standard.KY.OrderServicePlugIn
{
    /// <summary>
    /// 订单表头实体类
    /// </summary>
    class Order
    {
        public List<OrderEntry> FSaleOrderEntry { get; set; }
        /// <summary>
        /// ERP单据编号
        /// </summary>
        public string FBillNo { get ; set; }
        /// <summary>
        /// CRM单据编号
        /// </summary>
        public string F_abcd_CRM { get; set; }
        /// <summary>
        /// 单据类型
        /// </summary>
        public BillTypeID FBillTypeID;
        /// <summary>
        /// 业务员
        /// </summary>
        public SalerId FSalerId;
        /// <summary>
        /// 销售部门
        /// </summary>
        //public SaleDeptId FSaleDeptId;
        /// <summary>
        /// 客户名称
        /// </summary>
        public CustId FCustId;
        /// <summary>
        /// KY合同编号
        /// </summary>
        public string F_abcd_Text8 { get ; set      ; }
        /// <summary>
        /// 预计交货日期
        /// </summary>
        public DateTime F_abcd_Datetime { get  ; set  ; }
        /// <summary>
        /// 联系人
        /// </summary>
        public string F_abcd_Text9 { get   ; set      ; }
        /// <summary>
        /// 送货地址
        /// </summary>
        public string F_abcd_Text92 { get   ; set    ; }
        /// <summary>
        /// 联系电话
        /// </summary>
        public string F_abcd_Text91 { get   ; set     ; }
        /// <summary>
        /// 易购id
        /// </summary>
        public string F_UJED_Text { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string F_abcd_Remarks { get   ; set     ; }
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime FDate { get   ; set     ; }
        /// <summary>
        /// 物流公司
        /// </summary>
        public string FCODE { get   ; set    ; }
        /// <summary>
        /// 物流单号
        /// </summary>
        public string FCarryBillNo { get; set; }
    }

    #region 基础资料实体
    class BillTypeID
    {
        public string FNumber { get; set; }
    }
    class SalerId
    {
        public string FNumber { get; set; }
    }
    class SaleDeptId
    {
        public string FNumber { get; set; }
    }
    class CustId
    {
        public string FNumber { get; set; }
    }
    class MaterialId
    {
        public string FNumber { get; set; }
    }
    #endregion 基础资料实体


    /// <summary>
    /// 订单分录实体类
    /// </summary>
    class OrderEntry
    {
        /// <summary>
        /// 物料
        /// </summary>
        public MaterialId FMaterialId { get;set; }
        /// <summary>
        /// 退补类型
        /// </summary>
        public string  FReturnType { get;set; }
        /// <summary>
        /// 数量
        /// </summary>
        public decimal FPriceBaseQty { get; set; }
        /// <summary>
        /// 备注明细
        /// </summary>
        public string FEntryNote { get;set; }
        /// <summary>
        /// 要货日期
        /// </summary>
        public DateTime FDeliveryDate { get;set; }
    }



    class Trans
    {
        public List<TransEntry> FEntity;


        /// <summary>
        /// 申请组织
        /// </summary>
        public string Forg { get; set; }
        /// <summary>
        /// 申请日期
        /// </summary>
        public DateTime FDate { get; set;}
        /// <summary>
        /// 申请单号
        /// </summary>
        public string FBillNo { get; set; } 
        /// <summary>
        /// 调拨类型
        /// </summary>
        public string FTRANSTYPE { get; set;}
        /// <summary>
        /// id
        /// </summary>
        public string F_UJED_Text { get; set; }
    }
    class TransEntry
    {
        /// <summary>
        /// 物料
        /// </summary>
        public MaterialId FMaterialId { get; set; }
        /// <summary>
        /// 申请数量
        /// </summary>
        public decimal FQty{ get; set; }
    }
}
