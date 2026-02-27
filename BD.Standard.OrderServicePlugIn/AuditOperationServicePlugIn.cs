using Kingdee.BOS.App.Data;
using Kingdee.BOS.Core.DynamicForm.PlugIn;
using Kingdee.BOS.Core.DynamicForm.PlugIn.Args;
using Kingdee.BOS.Orm.DataEntity;
using Kingdee.BOS.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace BD.Standard.OrderServicePlugInV
{
    [Kingdee.BOS.Util.HotUpdate]
    [Description("销售订单【审核】服务插件")]
    public class AuditOperationServicePlugIn: AbstractOperationServicePlugIn
    {
        public override void OnPreparePropertys(Kingdee.BOS.Core.DynamicForm.PlugIn.Args.PreparePropertysEventArgs e)
        {
            base.OnPreparePropertys(e);
            
            e.FieldKeys.Add("F_abcd_tbcrm");
            e.FieldKeys.Add("FBillTypeID");
            e.FieldKeys.Add("FDate");
            e.FieldKeys.Add("FReceiveContact");
            e.FieldKeys.Add("FLinkMan");
            e.FieldKeys.Add("FLinkPhone");
            e.FieldKeys.Add("FRecConditionId");
            e.FieldKeys.Add("FNote");
            e.FieldKeys.Add("FMinPlanDeliveryDate");
            e.FieldKeys.Add("FDeliveryStatus");
            e.FieldKeys.Add("FStockOutQty");
            e.FieldKeys.Add("F_abcd_Text8");
            e.FieldKeys.Add("F_abcd_Text9");
            e.FieldKeys.Add("F_abcd_Text92");
            e.FieldKeys.Add("F_abcd_Text91");
            e.FieldKeys.Add("F_abcd_Remarks");
            e.FieldKeys.Add("F_abcd_CRM");
            e.FieldKeys.Add("F_abcd_Datetime");
            e.FieldKeys.Add("FPriceBaseQty");
            e.FieldKeys.Add("F_UJED_Text");
            e.FieldKeys.Add("FSalerId");
            e.FieldKeys.Add("FSaleDeptId");
            e.FieldKeys.Add("FCustId");
            e.FieldKeys.Add("FSaleOrderFinance");
            e.FieldKeys.Add("FMaterialId");
            e.FieldKeys.Add("FTaxPrice");
            e.FieldKeys.Add("FAllAmount");
            e.FieldKeys.Add("FPriceBaseQty");
        }
        public override void EndOperationTransaction(EndOperationTransactionArgs e)
        {
            base.EndOperationTransaction(e);
            string token=Http.GetToken();

            
            string billno=string.Empty;
            string exorderjson=string.Empty;
            string exentryjson=string.Empty;
            string Finance=string.Empty;
            string orderid = string.Empty;
            try
            {
                foreach (DynamicObject dataEntity in e.DataEntitys)
                {
                    if (Convert.ToInt32(dataEntity["F_abcd_tbcrm"]) == 0) continue;
                    #region 表单获取
                    Order or = new Order();
                    long fid = Convert.ToInt64(dataEntity["id"]);

                    billno = Convert.ToString(dataEntity["BillNo"]);
                    or.customItem172__c = Convert.ToString(dataEntity["BillNo"]);//单据编号

                    string billtype = Convert.ToString(((DynamicObject)dataEntity["BillTypeID"])["number"]);
                    if ((billtype.Equals("XSDD01_SYS") || billtype.Equals("XSDD03_SYS")))//判断单据类型是标准或OEM时
                    {
                        or.entityType = 11010003500001;
                        
                    }
                    else if (billtype.Equals("XSDD05_SYS_001")) //换货订单
                    {
                        or.entityType = 3066187687706923;
                    }
                    else if (billtype.Equals("XSDD03_SYS_01")) //维修订单
                    {
                        or.entityType = 3073569493090581;
                    }
                    else if (billtype.Equals("XSDD05_SYS")) //退货订单
                    {
                        or.entityType = 3107629939032354;
                    }
                    else continue;
                        
                    or.transactionDate = Convert.ToInt64((Convert.ToDateTime(dataEntity["Date"]) - TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1))).TotalMilliseconds);//下单日期

                    //or.po = Convert.ToString(dataEntity["F_abcd_CRM"]);//CRM单据编号
                    or.customItem173__c = Convert.ToString(dataEntity["F_abcd_Text8"]);//KY合同编号
                    or.deliveryDate = Convert.ToInt64((Convert.ToDateTime(dataEntity["F_abcd_Datetime"]) - TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1))).TotalMilliseconds);//预计交货日期
                    or.customItem174__c = Convert.ToString(dataEntity["F_abcd_Text9"]);//联系人

                    or.contactAddress = Convert.ToString(dataEntity["F_abcd_Text92"]);//送货地址

                    or.contactTel = Convert.ToString(dataEntity["F_abcd_Text91"]);//联系电话

                    or.comment = Convert.ToString(dataEntity["F_abcd_Remarks"]);//备注

                    //get获取销售易id
                    if ((DynamicObject)dataEntity["SalerId"]!=null){
                    string salername = Convert.ToString(((DynamicObject)dataEntity["SalerId"])["name"]);//业务员--->销售员
                    JArray ownerId = (JArray)JObject.Parse(Http.Get("", "  user where name='" + salername + "'"))["result"]["records"];
                    if (ownerId.Count() > 0) or.ownerId = Convert.ToInt64(ownerId[0]["id"].ToString());
                    }

                    if ((DynamicObject)dataEntity["SaleDeptId"] != null)
                    {
                        string deptname = Convert.ToString(((DynamicObject)dataEntity["SaleDeptId"])["name"]);//销售部门
                        JArray dimDepart = (JArray)JObject.Parse(Http.Get("", "   department where departname='" + deptname + "'"))["result"]["records"];
                        if (dimDepart.Count() > 0) or.dimDepart = Convert.ToInt64(dimDepart[0]["id"].ToString());
                    }

                    if ((DynamicObject)dataEntity["CustId"] != null)
                    {
                        string cusnumber = Convert.ToString(((DynamicObject)dataEntity["CustId"])["Number"]);//客户名称
                        JArray accountId = (JArray)JObject.Parse(Http.Get("", "  account where customItem167__c='" + cusnumber + "'"))["result"]["records"];
                        if (accountId.Count() > 0) or.accountId = Convert.ToInt64(accountId[0]["id"].ToString());
                    }

                    //收款条件
                    DynamicObject RecConditionid = ((DynamicObject)((DynamicObjectCollection)dataEntity["SaleOrderFinance"])[0]["RecConditionId"]);
                    string RecCondition = "";
                    if (!RecConditionid.IsNullOrEmptyOrWhiteSpace()) RecCondition = Convert.ToString(RecConditionid["name"]);
                    JObject ret = JObject.Parse(Http.Get("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order/description", ""));
                    JArray fields = (JArray)ret["data"]["fields"];
                    for (int i = 0; i < fields.Count; i++)
                    {
                        Boolean flag = false;
                        if (flag) break;
                        JObject field = (JObject)fields[i];
                        if (field["label"].ToString().Equals("收款条件"))
                        {
                            JArray selects = (JArray)field["selectitem"];
                            for (int j = 0; j < selects.Count; j++)
                            {
                                JObject select = (JObject)selects[j];
                                if (select["label"].ToString().Equals(RecCondition))
                                {
                                    or.customItem175__c = select["apiKey"].ToString();
                                    flag = true;
                                    break;
                                }
                                    
                            }
                            if (!flag)
                            {
                                Finance = "收款条件名称未匹配到CRM的收款条件;";
                            }
                        }
                            
                    }
                    Dictionary<string, object> json = new Dictionary<string, object> { { "data", or } };
                    
                    
                    string result = string.Empty;
                    //单据类型是标准或OEM时,修改原订单
                    if (!string.IsNullOrWhiteSpace(dataEntity["F_UJED_Text"].ToString()))
                    {
                        Http.PATCH("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order/actions/deactivation?recordId=" + dataEntity["F_UJED_Text"].ToString());

                        var jsonSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
                        string patchjson=JsonConvert.SerializeObject(json, Newtonsoft.Json.Formatting.Indented, jsonSetting);
                        result =Http.PATCH1("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order/" + dataEntity["F_UJED_Text"].ToString(), patchjson);
                        wyj_DLL_TXT.TXT.writestr("修改：" + patchjson+"\r\n"+ result.ToString(), "D:\\erp销售订单程序\\log\\");
                        if (JObject.Parse(result)["code"].ToString().Equals("200"))
                        {
                            wyj_DLL_TXT.TXT.writestr("单据编号修改：" + billno,"D:\\erp销售订单程序\\log\\");
                        }
                        continue;
                    }
                    string orderjson = JsonConvert.SerializeObject(json);
                    exorderjson = orderjson;
                    wyj_DLL_TXT.TXT.writestr("单据编号：" + billno + "\r\n原订单号：" + dataEntity["F_UJED_Text"].ToString() + "\r\n"+ orderjson + "\r\n==============================分割线====================================", "Plugin", "D:\\erp销售订单程序\\log\\");
                     result = Http.PreOrgPost("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order", orderjson);

                    if (JObject.Parse(result)["code"].ToString().Equals("200"))
                    {
                        orderid = JObject.Parse(result)["data"]["id"].ToString();
                        #region 明细信息
                        DynamicObjectCollection saleOrderEntry = dataEntity["SaleOrderEntry"] as DynamicObjectCollection;
                        foreach (DynamicObject sale in saleOrderEntry)
                        {
                            OrderEntry orEntry = new OrderEntry();
                            orEntry.entityType = 11010001900001;
                            orEntry.orderId = Convert.ToInt64(orderid);
                            string number = Convert.ToString(((DynamicObject)sale["MaterialId"])["Number"]);//物料名称
                            JArray productId = (JArray)JObject.Parse(Http.Get("", "  product where customItem138__c='" + number + "'"))["result"]["records"];
                            if (productId.Count() > 0) orEntry.productId = Convert.ToInt64(productId[0]["id"].ToString());
                            //orEntry.productId = Convert.ToInt64(JObject.Parse(Http.Get("", " product where customItem138__c=05261007"))["result"]["records"][0]["id"].ToString());//钢网
                            orEntry.unitPrice = Convert.ToDecimal(sale["TaxPrice"]);//含税单价
                            orEntry.priceTotal = Convert.ToDecimal(sale["AllAmount"]);//含税金额------------价税合计
                            orEntry.quantity = Convert.ToDecimal(sale["PriceBaseQty"]);//销售数量
                            Dictionary<string, object> jsonentry = new Dictionary<string, object> { { "data", orEntry } };
                            string entryjson = JsonConvert.SerializeObject(jsonentry);
                            exentryjson += entryjson + "\r\n";
                            wyj_DLL_TXT.TXT.writestr("单据编号：" + billno + "\r\n" + entryjson + "\r\n==============================分割线====================================", "Plugin", "D:\\erp销售订单程序\\log\\");
                            string resultentry = Http.PreOrgPost("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/orderProduct", entryjson);

                        }
                        #endregion 明细信息

                        Http.PATCH("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order/actions/activation?recordId=" + orderid);
                        string crm = JObject.Parse(result)["data"]["name"].ToString();
                        string sql = string.Format("update T_SAL_ORDER set F_UJED_Text='{0}',F_abcd_CRM='{1}' where fbillno='{2}'",orderid, crm, billno);
                        
                        wyj_DLL_TXT.TXT.writestr("订单以生效,更新：" + sql + "\r\n" + crm+";"+ orderid + "\r\n==============================分割线====================================", "Plugin", "D:\\erp销售订单程序\\log\\");
                        DBUtils.Execute(this.Context, sql.ToString());
                    }
                    else
                    {
                        wyj_DLL_TXT.TXT.writestr("单据编号：" + billno + "\r\n" + orderjson + "\r\n" + JObject.Parse(result)["msg"].ToString() + "\r\n==============================分割线====================================", "PluginFail", "D:\\erp销售订单程序\\log\\");
                        throw new Exception("单据编号：" + billno + "\r\n" + orderjson + "\r\n" + JObject.Parse(result)["msg"].ToString());
                    }
                       

                    

                    //#region 物流跟踪明细
                    //DynamicObjectCollection salOrderTrace = dataEntity["SalOrderTrace"] as DynamicObjectCollection;
                    //foreach (DynamicObject salOrder in salOrderTrace)
                    //{
                    //    DateTime carryBillno = Convert.ToDateTime(salOrder["CarryBillNo"]);//物流单号
                    //    string deliverystatus = Convert.ToString(salOrder["DeliveryStatus"]);//物流状态----------------->开票状态
                    //    Decimal rpamount = Convert.ToDecimal(salOrder["RPAmount"]);//返利金额--------------->回款金额
                    //    Decimal stockOutQty = Convert.ToDecimal(salOrder["StockOutQty"]);//累计出库数量
                    //}
                    //# endregion 物流跟踪明细
                    #endregion 表单获取



                    /*  #region 存储写法
                        string fid = Convert.ToString(dataEntity["id"]);

                        string type = Convert.ToString(((DynamicObject)dataEntity["BillTypeID"])["number"]);
                        if (!type.Equals("XSDD01_SYS") || type.Equals("XSDD03_SYS")) return;//判断单据类型是否是标或OEM
                        DynamicObjectCollection datas = DBUtils.ExecuteDynamicObject(this.Context, "exec zzb_getPayment '" + fid + "'");
                        if (datas.Count() == 0) return;
                        foreach (DynamicObject item in datas)
                        {
                            Order or = new Order();
                            billno = item["fbillno"].ToString();
                            or.customItem172__c = item["customItem172__c"].ToString(); //单据编号
                            or.entityType = Convert.ToInt64(item["entityType"].ToString()); //单据类型 :标准销售订单与OEM销售订单
                            or.transactionDate = Convert.ToInt64((Convert.ToDateTime(item["transactionDate"].ToString()) - TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1))).TotalMilliseconds); //下单时间
                            or.customItem173__c = item["customItem173__c"].ToString(); //KY合同编号
                            or.deliveryDate = Convert.ToInt64((Convert.ToDateTime(item["deliveryDate"].ToString()) - TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1))).TotalMilliseconds); //预计交货日期
                            or.customItem174__c = item["customItem174__c"].ToString(); //联系人
                            or.contactAddress = item["contactAddress"].ToString(); //送货地址
                            or.contactTel = item["contactTel"].ToString(); //联系电话
                            or.comment = item["comment"].ToString(); //备注
                            //销售员    获取名称，需根据crm接口查询内码
                            string salername = item["salername"].ToString();
                            JArray ownerId = (JArray)JObject.Parse(Http.Get("", " id from user where name='" + salername + "'"))["result"]["records"];
                            if (ownerId.Count() > 0) or.ownerId = Convert.ToInt64(ownerId[0]["id"].ToString());

                            //销售部门     获取名称，需根据crm接口查询内码
                            string deptname = item["deptname"].ToString();
                            JArray dimDepart = (JArray)JObject.Parse(Http.Get("", " id from  department where departname='" + deptname + "'"))["result"]["records"];
                            if (dimDepart.Count() > 0) or.dimDepart = Convert.ToInt64(dimDepart[0]["id"].ToString());

                            //客户名称   获取编码，需根据crm接口查询内码
                            string cusnumber = item["cusnumber"].ToString();
                            JArray accountId = (JArray)JObject.Parse(Http.Get("", " id from  account where customItem167__c='" + cusnumber + "'"))["result"]["records"];
                            if (accountId.Count() > 0) or.accountId = Convert.ToInt64(accountId[0]["id"].ToString());

                            string RecConditionid = item["RecCondition"].ToString(); //收款条件  获取名称，需根据crm接口查询内码
                            JObject ret = JObject.Parse(Http.Get("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order/description", ""));
                            JArray fields = (JArray)ret["data"]["fields"];
                            Boolean flag = false;
                            for (int i = 0; i < fields.Count; i++)
                            {
                                if (flag) break;
                                JObject field = (JObject)fields[i];
                                if (field["label"].ToString().Equals("收款条件"))
                                {
                                    JArray selects = (JArray)field["selectitem"];
                                    for (int j = 0; j < selects.Count; j++)
                                    {
                                        JObject select = (JObject)selects[j];
                                        if (select["label"].ToString().Equals(RecConditionid))
                                        {
                                            or.customItem175__c = select["apiKey"].ToString();
                                            flag = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            Dictionary<string, object> json = new Dictionary<string, object> { { "data", or } };
                            string orderjson = JsonConvert.SerializeObject(json);
                            wyj_DLL_TXT.TXT.writestr("单据编号：" + billno + "\r\n" + orderjson + "\r\n==============================分割线====================================", "Plugin", "D:\\erp销售订单程序\\log\\");
                            //删除原订单
                            if (!string.IsNullOrEmpty(item["F_UJED_Text"].ToString()))
                            {
                                Http.Delete("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order/"+ item["F_UJED_Text"].ToString());
                            }
                            string result = Http.PreOrgPost("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order", orderjson);
                            //状态成功200,反写数据赋值
                            //string result = "{\"code\": 200,  \"msg\": \"成功\", \"data\": {  \"id\": 10001 }}";
                            if (JObject.Parse(result)["code"].ToString().Equals("200"))
                            {
                                string orderid = JObject.Parse(result)["data"]["id"].ToString();
                                string crmname = JObject.Parse(result)["data"]["name"].ToString();
                                DBUtils.Execute(this.Context, "update  T_SAL_ORDER set F_UJED_Text='" + orderid + "',F_abcd_CRM='"+ crmname + "' where fid='" + fid + "'"); //crmid反写
                                                                                                                                                //根据表头fid查询销售订单单据体
                                DynamicObjectCollection dataSetEntry = DBUtils.ExecuteDynamicObject(this.Context, "exec zzb_getPaymentEntry '" + fid + "'");
                                if (dataSetEntry.Count() > 0)
                                {
                                    foreach (DynamicObject itemEntry in dataSetEntry)
                                    {
                                        OrderEntry orEntry = new OrderEntry();
                                        orEntry.entityType = Convert.ToInt64(itemEntry["entityType"].ToString());//明细类型
                                        orEntry.orderId = Convert.ToInt64(orderid); //crm订单id
                                                                                    //获取物料编码，需根据crm接口查询内码
                                        string number = itemEntry["number"].ToString();
                                        JArray productId = (JArray)JObject.Parse(Http.Get("", " id  from  product where customItem138__c='" + number + "'"))["result"]["records"];
                                        if (productId.Count() > 0) orEntry.productId = Convert.ToInt64(productId[0]["id"].ToString());
                                        orEntry.unitPrice = Convert.ToDecimal(itemEntry["unitPrice"].ToString());//含税单价
                                        orEntry.priceTotal = Convert.ToDecimal(itemEntry["priceTotal"].ToString()); //价税合计
                                        orEntry.quantity = Convert.ToDecimal(itemEntry["quantity"].ToString());//销售数量
                                        Dictionary<string, object> jsonentry = new Dictionary<string, object> { { "data", orEntry } };

                                        wyj_DLL_TXT.TXT.writestr("单据编号：" + billno + "\r\n" + JsonConvert.SerializeObject(jsonentry) + "\r\n==============================分割线====================================", "Plugin", "D:\\erp销售订单程序\\log\\");

                                        string resultentry = Http.PreOrgPost("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/orderProduct", JsonConvert.SerializeObject(jsonentry));
                                        //string resultentry = "{\"code\": 400,  \"msg\": \"成功\", \"data\": {  \"id\": 10001 }}";
                                        if (!JObject.Parse(resultentry)["code"].ToString().Equals("200"))
                                        {
                                            wyj_DLL_TXT.TXT.writestr("单据编号为:" + item["fbillno"].ToString() + ",明细" + itemEntry["fentryid"].ToString() + "物料编码:" + number + " 在接口请求时不成功", "ErrorEntry", "D:\\erp销售订单程序\\log\\");
                                            wyj_DLL_TXT.TXT.writestr(resultentry + "\r\n==========================================================", "ErrorEntry", "D:\\erp销售订单程序\\log\\");
                                            DBUtils.Execute(this.Context, "update T_SAL_ORDER set F_UJED_Text='errorEntry' where fid='" + fid + "'");
                                            break;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                wyj_DLL_TXT.TXT.writestr("单据编号为:" + item["fbillno"].ToString() + ",在接口请求时不成功", "Error", "D:\\erp销售订单程序\\log\\");
                                wyj_DLL_TXT.TXT.writestr(orderjson + "\r\n==============================分割线====================================", "D:\\erp销售订单程序\\log\\");
                                DBUtils.Execute(this.Context, "update T_SAL_ORDER set F_UJED_Text='error' where fid='" + fid + "'");
                            }
                        }
                        #endregion 存储写法
*/
                }
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(orderid))
                {
                    Http.Delete("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order/" + orderid );
                }
                StringBuilder sb = new StringBuilder();
                sb.Append(" =====================================↓ 订单异常信息 ↓========================================\r\n");
                sb.Append("引发异常的方法：" + ex.TargetSite + "\r\n");
                sb.Append("异常堆栈信息：" + ex.StackTrace + "\r\n");
                sb.Append("异常消息：\r\n");
                sb.Append("单据编号：" + billno + "\r\n");
                sb.Append("表头json:\r\n" + exorderjson + "\r\n");
                sb.Append("表体json:\r\n" + exentryjson + "\r\n");
                sb.Append("匹配收款条件:\r\n" + Finance + "\r\n");
                sb.Append(" =====================================↑ 订单异常信息 ↑========================================\r\n");
                wyj_DLL_TXT.TXT.writestr(sb.ToString(), "PluginError", "D:\\erp销售订单程序\\log\\");
                throw new Exception(sb.ToString());
            }
            
            
        }
    }
}
