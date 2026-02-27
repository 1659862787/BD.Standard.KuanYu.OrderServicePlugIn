using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BD.Standard.OrderServicePlugInXV

{
    class Order
    {

        /// <summary>
        /// ERP单据编号
        /// </summary>
        public string customItem172__c { get ; set; }
        /// <summary>
        /// 原订单号
        /// </summary>
        public long orderId { get; set; }
        /// <summary>
        /// 单据类型
        /// </summary>
        public long entityType { get; set; }
        /// <summary>
        /// 业务员
        /// </summary>
        public long ownerId { get ; set ; }
        /// <summary>
        /// 销售部门
        /// </summary>
        public long dimDepart { get  ; set    ; }
        /// <summary>
        /// 客户名称
        /// </summary>
        public long accountId { get  ; set    ; }
        /// <summary>
        /// KY合同编号
        /// </summary>
        public string customItem173__c { get ; set      ; }
        /// <summary>
        /// 预计交货日期
        /// </summary>
        public long deliveryDate { get  ; set  ; }
        /// <summary>
        /// 联系人
        /// </summary>
        public string customItem174__c { get   ; set      ; }
        /// <summary>
        /// 送货地址
        /// </summary>
        public string contactAddress { get   ; set    ; }
        /// <summary>
        /// 联系电话
        /// </summary>
        public string contactTel { get   ; set     ; }
        /// <summary>
        /// 备注
        /// </summary>
        public string comment { get   ; set     ; }
        /// <summary>
        /// 日期
        /// </summary>
        public long transactionDate { get   ; set     ; }
        /// <summary>
        /// 收款条件
        /// </summary>
        public string customItem175__c { get   ; set    ; }
    }

    class OrderEntry
    {
        
        public long entityType { get;set; }
        public long orderId { get;set; }
        /// <summary>
        /// 产品
        /// </summary>
        public long productId { get;set; }
        /// <summary>
        /// 数量
        /// </summary>
        public decimal quantity { get;set; }
        /// <summary>
        /// 含税单价
        /// </summary>
        public decimal unitPrice { get;set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal priceTotal { get;set; }
    }
}
