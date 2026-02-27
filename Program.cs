
using Kingdee.BOS.WebApi.Client;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using wyj_DLL_DB;

namespace BD.Standard.KY.OrderServicePlugIn
{
    public class Program
    {
        static DB db = null;
        static void Main(string[] args)
        {

            //db = new DB("server=192.168.2.153;pwd=kingdee1!;uid=sa;database=上海宽域（正式环境）");
            string arg = "5";
            //arg = Console.ReadLine();
            if (args.Count() > 0) arg = args[0];
            string token = Http.GetToken(); //获取token
            Console.WriteLine(token);
            #region 退换修货订单
            if (arg.Equals("1"))
            {
                string exception = "";
                try
                {
                    //获取customEntity6__c退换货订单id集合，判断中间库/销售订单是否存在此id单据来调用接口
                    JArray records = (JArray)JObject.Parse(Http.Get("", "id FROM customEntity6__c where approvalStatus=3"))["result"]["records"];//审核状态 3
                    foreach (JObject record in records)
                    {
                        #region 订单表头数据

                        #region 判断易采购CRM单据编号在hr系统是否已经存在
                        long id = Convert.ToInt64(record["id"].ToString());
                        DataSet dataSet = db.getDataSet(" select * from T_sal_order where F_UJED_Text='" + id + "'");
                        if (dataSet.Tables[0].Rows.Count > 0) continue;
                        #endregion 判断易采购CRM单据编号在hr系统是否已经存在

                        JObject result = (JObject)JObject.Parse(Http.Get("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/customEntity6__c/", "" + id))["data"];

                        /*string str = "{\r\n  \"dimIndustry\": null,\r\n  \"groupId\": 2805974061744384,\r\n  \"ownerId\": 2739499307728974,\r\n  \"dimArea\": null,\r\n  \"createdAt\": 1686027865299,\r\n  \"applicantId-label\": \"李瑞雯\",\r\n  \"customItem11__c\": 1685980800000,\r\n  \"belongId\": 2599496489402533,\r\n  \"id\": 2805973796946189,\r\n  \"applicantId\": 2739499307728974,\r\n  \"customItem7__c\": \" \",\r\n  \"customItem4__c-label\": \"内蒙古云数智汇科技有限公司\",\r\n  \"updatedAt\": 1688442691802,\r\n  \"customItem3__c\": null,\r\n  \"updatedBy\": 2739499172577452,\r\n  \"entityType\": 2599496660353172,\r\n  \"deleteFlg\": 0,\r\n  \"customItem2__c-label\": \"SO#20230501-1222\",\r\n  \"dimProduct\": null,\r\n  \"customItem12__c\": null,\r\n  \"updatedBy-label\": \"李本海\",\r\n  \"name\": \"KY2023-178\",\r\n  \"createdBy-label\": \"李瑞雯\",\r\n  \"entityType-label\": \"换货订单\",\r\n  \"customItem6__c\": null,\r\n  \"customItem2__c\": 2755371190812974,\r\n  \"ownerId-label\": \"李瑞雯\",\r\n  \"customItem9__c\": \" \",\r\n  \"customItem10__c\": \"设备出现故障无法远程升级处理\",\r\n  \"offlineDataKey\": 0,\r\n  \"customItem13__c\": null,\r\n  \"lockStatus\": 1,\r\n  \"workflowStageName\": null,\r\n  \"territoryId\": null,\r\n  \"customItem1__c\": \"XSDD004996\",\r\n  \"customItem5__c\": \"KY0420220860\",\r\n  \"currencyUnit\": null,\r\n  \"objectId\": 2599496489402533,\r\n  \"approvalStatus\": 3,\r\n  \"customItem8__c\": \" \",\r\n  \"entityId\": 2599496489402533,\r\n  \"entityType-labelKey\": \"XdMDBizTp.customEntity6__c.defaultBusiType\",\r\n  \"innerGroupId\": 2805974061744384,\r\n  \"dimDepart-label\": \"东北大区\",\r\n  \"customItem14__c\": null,\r\n  \"createdBy\": 2739499307728974,\r\n  \"dimDepart\": 2739467641684121,\r\n  \"tenantId\": 2596721941713180,\r\n  \"customItem4__c\": 2749520931799272,\r\n  \"currencyRate\": null,\r\n  \"dimBusiness\": null\r\n}";


                        result = (JObject)JObject.Parse(str);*/
                        exception=result.ToString();

                        List<OrderEntry> orderEntrys = new List<OrderEntry>();
                        Order or = new Order();
                        or.FBillNo = result["customItem1__c"].ToString();//ERP单据编号
                        or.F_abcd_CRM = result["name"].ToString();//CRM单据编号
                        BillTypeID billTypeID = new BillTypeID();
                        switch (result["entityType"].ToString())//单据类型
                        {
                            /*case "2599496660353172":
                                {
                                    billTypeID.FNumber = "XSDD05_SYS_001";//换货订单
                                    break;
                                }

                            case "2599497190817964":
                                {
                                    billTypeID.FNumber = "XSDD05_SYS";//退货订单
                                    break;
                                }*/
                            case "2599497954181254":
                                {
                                    billTypeID.FNumber = "XSDD03_SYS_01";//维修订单
                                    break;
                                }
                            default: { continue; }
                        }
                        or.FBillTypeID = billTypeID;

                        //业务员
                        SalerId salerid = new SalerId();
                        string ownername = Convert.ToString(JObject.Parse(Http.Get("", " name FROM  user where id='" + result["ownerId"].ToString() + "'"))["result"]["records"][0]["name"].ToString());
                        dataSet = db.getDataSet(" select fnumber from T_BD_PERSON a inner join T_BD_PERSON_L b on a.FPERSONID=b.FPERSONID where b.fname='" + ownername + "'");
                        if (dataSet.Tables[0].Rows.Count > 0) salerid.FNumber = dataSet.Tables[0].Rows[0].ItemArray[0].ToString();
                        //salerid.FNumber = "yuangong1";
                        or.FSalerId = salerid;

                        //销售部门
                        /*SaleDeptId saledeptid = new SaleDeptId();
                        JObject dimDepart = JObject.Parse(Http.Get("", "departName FROM   department where id='" + result["dimDepart"].ToString() + "'"));
                        string dim = dimDepart["result"].ToString();
                        if (!string.IsNullOrEmpty(dim))
                        {
                            string dimDepartname = Convert.ToString(dimDepart["result"]["records"][0]["departName"].ToString());
                            dataSet = db.getDataSet(" select fnumber from T_BD_DEPARTMENT a inner join T_BD_DEPARTMENT_L b on a.FDEPTID=b.FDEPTID where b.fname='" + dimDepartname + "'");
                            if (dataSet.Tables[0].Rows.Count > 0) saledeptid.FNumber = dataSet.Tables[0].Rows[0].ItemArray[0].ToString();
                        }*/
                        //saledeptid.FNumber = "BM000001";
                        //or.FSaleDeptId = saledeptid;

                        //客户名称
                        CustId cusid = new CustId();
                        string customItem4 = Convert.ToString(JObject.Parse(Http.Get("", "accountName FROM  account where id='" + result["customItem4__c"].ToString() + "'"))["result"]["records"][0]["accountName"].ToString());
                        dataSet = db.getDataSet(" select fnumber from T_BD_CUSTOMER a inner join T_BD_CUSTOMER_L b on a.FCUSTID=b.FCUSTID where b.fname='" + customItem4 + "'");
                        if (dataSet.Tables[0].Rows.Count > 0) cusid.FNumber = dataSet.Tables[0].Rows[0].ItemArray[0].ToString();
                        //cusid.FNumber = "HYH00001";//客户名称
                        or.FCustId = cusid;


                        or.F_abcd_Text8 = result["customItem5__c"].ToString();//KY合同编号
                        or.F_abcd_Text9 = result["customItem7__c"].ToString();//联系人
                        or.F_abcd_Text92 = result["customItem8__c"].ToString();//送货地址
                        or.F_abcd_Text91 = result["customItem9__c"].ToString();//联系电话
                        or.F_abcd_Remarks = result["customItem10__c"].ToString();//备注退换货原因

                        if (!string.IsNullOrEmpty(result["customItem6__c"].ToString()))
                        {
                            or.F_abcd_Datetime = new DateTime(new DateTime(1970, 1, 1, 8, 0, 0).Ticks + Convert.ToInt64(result["customItem6__c"].ToString()) * 10000);
                        }//预计交货日期不为空
                        else or.F_abcd_Datetime = Convert.ToDateTime(DateTime.Now.ToString());
                        if (!string.IsNullOrEmpty(result["customItem11__c"].ToString()))
                        {
                            or.FDate = new DateTime(new DateTime(1970, 1, 1, 8, 0, 0).Ticks + Convert.ToInt64(result["customItem11__c"].ToString()) * 10000);
                        }//日期
                        else or.FDate = Convert.ToDateTime(DateTime.Now.ToString());
                        or.F_UJED_Text = id.ToString();//易购id
                        #endregion 订单表头数据


                        #region 明细
                        JArray entryRecords = (JArray)JObject.Parse(Http.Get("", " id from customEntity7__c where customItem1__c=" + id))["result"]["records"];
                        foreach (JObject entryRecord in entryRecords)
                        {
                            long entryId = Convert.ToInt64(entryRecord["id"].ToString());
                            JObject resultentry = (JObject)JObject.Parse(Http.Get("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/customEntity7__c/" + entryId, ""))["data"];
                            OrderEntry orentry = new OrderEntry();
                            if (!string.IsNullOrEmpty(resultentry["customItem3__c"].ToString())) orentry.FDeliveryDate = new DateTime(new DateTime(1970, 1, 1, 8, 0, 0).Ticks + Convert.ToInt64(resultentry["customItem3__c"].ToString()) * 10000);//要货日期
                            else orentry.FDeliveryDate = Convert.ToDateTime(DateTime.Now.ToString());

                            //存货编码-- > 物料
                            MaterialId materialId = new MaterialId();
                            materialId.FNumber = resultentry.Property("customItem5__c")==null?"": resultentry["customItem5__c"].ToString();
                            //materialId.FNumber = resultentry["customItem5__c"].ToString();
                            //materialId.FNumber = "WL001";//存货编码-->物料
                            orentry.FMaterialId = materialId;

                            string type = resultentry["customItem6__c"].ToString();
                            if (type.Equals("1"))
                            {
                                orentry.FReturnType = "SEND";
                            }
                            else if (type.Equals("2"))
                            {
                                orentry.FReturnType = "RETURN";
                            }
                            orentry.FPriceBaseQty = Convert.ToDecimal(resultentry["customItem7__c"].ToString());//数量
                            orentry.FEntryNote = resultentry["customItem8__c"].ToString();//备注
                            orderEntrys.Add(orentry);
                        }
                        if(orderEntrys.Count>0) or.FSaleOrderEntry = orderEntrys;

                        #endregion 明细

                        wyj_DLL_TXT.TXT.writestr(or + "\r\n↑3==============================分割线====================================", "Http", "D:\\erp销售订单程序\\log\\");

                        #region 封装json数据，
                        Dictionary<string, object> json = new Dictionary<string, object>
                        {
                        { "IsAutoSubmitAndAudit", true },
                        { "ValidateFlag", false },
                        { "Model", or }
                         };
                        var jsonSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
                        string orderjson = JsonConvert.SerializeObject(json, Formatting.Indented, jsonSetting);
                        wyj_DLL_TXT.TXT.writestr(orderjson, "Http", "D:\\erp销售订单程序\\log\\");
                        Dictionary<string, object> hash = Http.K3CloudApi();
                        string saveresult = "";
                        if (Convert.ToInt64(hash["result"]) == 1)
                        {
                            saveresult = ((K3CloudApiClient)hash["client"]).Save("SAL_SaleOrder", orderjson);
                        }

                        wyj_DLL_TXT.TXT.writestr(saveresult + "\r\n==============================分割线====================================", "Http", "D:\\erp销售订单程序\\log\\");
                        #endregion
                    }
                }
                catch (Exception ex)
                {
                     wyj_DLL_TXT.TXT.writestr("=========1:退换货================分割线======================\r\n" + ex.Message + "\r\n" + ex.TargetSite+ "\r\nexception:" + exception, "Http", "D:\\erp销售订单程序\\log\\");
                }
            }
            #endregion 退换修货订单

            #region 调拨申请单
            if (arg.Equals("2"))
            {
                try
                {
                    JArray records = (JArray)JObject.Parse(Http.Get("", " id from customEntity9__c where approvalStatus=3"))["result"]["records"];//审核状态 3
                    foreach (JObject record in records)
                    {

                        #region 判断易采购CRM单据编号在hr系统是否已经存在
                        long id = Convert.ToInt64(record["id"].ToString());
                        DataSet dataSet = db.getDataSet(" select * from T_STK_STKTRANSFERAPP where F_UJED_Text='" + id + "'");
                        if (dataSet.Tables[0].Rows.Count > 0) continue; 
                        #endregion 判断易采购CRM单据编号在hr系统是否已经存在

                        #region 调拨单表头
                        JObject result = (JObject)JObject.Parse(Http.Get("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/customEntity9__c/", "" + id))["data"];
                        List<TransEntry> orderEntrys = new List<TransEntry>();
                        Trans or = new Trans();
                        //默认申请组织
                        or.FTRANSTYPE=result["customItem20__c"].ToString().Equals("1")? "InnerOrgTransfe": "OverOrgTransfer";//调拨类型   组织内调拨 InnerOrgTransfe 、跨组织调拨 OverOrgTransfer
                        or.FDate= new DateTime(new DateTime(1970, 1, 1, 8, 0, 0).Ticks + Convert.ToInt64(result["customItem21__c"].ToString()) * 10000);//申请日期
                        or.F_UJED_Text = id.ToString();
                        #endregion 调拨单表头


                        #region 明细
                        JArray entryRecords = (JArray)JObject.Parse(Http.Get("", "id from customEntity10__c where customItem1__c=" + id))["result"]["records"];
                        foreach (JObject entryRecord in entryRecords)
                        {
                            long entryId = Convert.ToInt64(entryRecord["id"].ToString());
                            JObject resultentry = (JObject)JObject.Parse(Http.Get("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/customEntity10__c/" + entryId, ""))["data"];
                            TransEntry orentry = new TransEntry();
                            MaterialId materialId = new MaterialId();
                            materialId.FNumber = resultentry.Property("customItem3__c") == null ? "" : resultentry["customItem3__c"].ToString();
                            //materialId.FNumber=resultentry["customItem3__c"].ToString();//存货编码-->物料
                            //materialId.FNumber = "WL001";//存货编码-->物料
                            orentry.FMaterialId = materialId;
                            orentry.FQty = Convert.ToDecimal(resultentry["customItem4__c"].ToString());//数量
                            //调出仓库5调入6调出
                            //组织7调入8
                            orderEntrys.Add(orentry);
                        }
                        if(orderEntrys.Count>0) or.FEntity = orderEntrys;

                        #endregion 明细

                        #region 封装json数据
                        Dictionary<string, object> json = new Dictionary<string, object>
                        {
                            {"IsAutoSubmitAndAudit",true },
                            { "ValidateFlag", false },
                            { "Model", or }
                        };
                        var jsonSetting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
                        string orderjson = JsonConvert.SerializeObject(json, Formatting.Indented, jsonSetting);
                        wyj_DLL_TXT.TXT.writestr(orderjson, "Http", "D:\\erp销售订单程序\\log\\");
                        Dictionary<string, object> hash = Http.K3CloudApi();
                        string saveresult = "";
                        if (Convert.ToInt64(hash["result"]) == 1)
                        {
                            saveresult = ((K3CloudApiClient)hash["client"]).Save("STK_TRANSFERAPPLY", orderjson);
                        }
                        wyj_DLL_TXT.TXT.writestr(saveresult + "\r\n==============================分割线====================================", "Http", "D:\\erp销售订单程序\\log\\");
                        #endregion
                    }
                }
                catch (Exception ex)
                {
                    wyj_DLL_TXT.TXT.writestr("=========1:调拨================分割线======================\r\n"+ex.Message+"\r\n"+ex.StackTrace, "Http", "D:\\erp销售订单程序\\log\\");
                }
            }
            #endregion 调拨申请单


            #region 历史数据导入
            if (arg.Equals("3"))
            {
                //查询销售订单单据头数据，单据类型为标准、OEM销售订单。传输F_UJED_Text(传输数据反写的crmid)为空的数据
                string billno = string.Empty;
                try
                {
                    DataSet dataSet = db.getDataSet("exec zzb_getPayment ''");
                    if (dataSet.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow item in dataSet.Tables[0].Rows)
                        {
                            if(!string.IsNullOrEmpty(item["F_UJED_Text"].ToString().Trim())) continue;
                            Order1 or = new Order1();
                            string fid = item["fid"].ToString();
                            billno=item["customItem172__c"].ToString();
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
                            JArray ownerId = (JArray)JObject.Parse(Http.Get("", " id from user where name='"+ salername + "'"))["result"]["records"];
                            if (ownerId.Count() > 0) or.ownerId = Convert.ToInt64(ownerId[0]["id"].ToString());

                            //销售部门     获取名称，需根据crm接口查询内码
                            string deptname = item["deptname"].ToString();
                            JArray dimDepart=(JArray)JObject.Parse(Http.Get("", " id from  department where departname='" + deptname + "'"))["result"]["records"];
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
                            Dictionary<string, object> json = new Dictionary<string, object>{{ "data", or }};
                            string orderjson = JsonConvert.SerializeObject(json);
                            string result = Http.PreOrgPost("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order", orderjson);
                            //状态成功200,反写数据赋值
                            //string result = "{\"code\": 200,  \"msg\": \"成功\", \"data\": {  \"id\": 10001 }}";
                            if (JObject.Parse(result)["code"].ToString().Equals("200"))
                            {
                                string orderid = JObject.Parse(result)["data"]["id"].ToString();
                                string  crmid= JObject.Parse(result)["data"]["name"].ToString();
                                db.getDataSet("update  T_SAL_ORDER set F_abcd_CRM='"+ crmid + "',F_UJED_Text='" + orderid + "' where fid='"+fid+"'"); //crmid反写
                                //根据表头fid查询销售订单单据体
                                DataSet dataSetEntry = db.getDataSet("exec zzb_getPaymentEntry '" + fid + "'");
                                if (dataSetEntry.Tables[0].Rows.Count > 0)
                                {
                                    foreach (DataRow itemEntry in dataSetEntry.Tables[0].Rows)
                                    {
                                        OrderEntry1 orEntry = new OrderEntry1();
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
                                        string resultentry = Http.PreOrgPost("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/orderProduct", JsonConvert.SerializeObject(jsonentry));
                                        //string resultentry = "{\"code\": 400,  \"msg\": \"成功\", \"data\": {  \"id\": 10001 }}";
                                        if (!JObject.Parse(resultentry)["code"].ToString().Equals("200"))
                                        {
                                            wyj_DLL_TXT.TXT.writestr("单据编号为:" + item["fbillno"].ToString() + ",明细"+ itemEntry["fentryid"].ToString() +"物料编码:"+ number + " 在接口请求时不成功", "ErrorEntrys", "D:\\erp销售订单程序\\log\\");
                                            wyj_DLL_TXT.TXT.writestr(resultentry + "\r\n==============================分割线====================================", "ErrorEntry", "D:\\erp销售订单程序\\log\\");
                                            db.getDataSet("update T_SAL_ORDER set F_UJED_Text='errorEntry' where fid='" + fid + "'");
                                            break;

                                        }
                                    }
                                }
                            }
                            else
                            {
                                wyj_DLL_TXT.TXT.writestr("单据编号为:" + item["fbillno"].ToString() + ",在接口请求时不成功", "Errors", "D:\\erp销售订单程序\\log\\");
                                wyj_DLL_TXT.TXT.writestr(orderjson + "\r\n==============================分割线====================================", "D:\\erp销售订单程序\\log\\");
                                db.getDataSet("update T_SAL_ORDER set F_UJED_Text='error' where fid='"+fid+"'");
                            }
                        }
                    }
                }catch (Exception ex) { wyj_DLL_TXT.TXT.writestr("单据编号:"+ billno+"运行时出现异常；信息：" + ex.Message + "\r\n==============================分割线====================================", "Exception", "D:\\erp销售订单程序\\log\\"); }
                





            }
            #endregion 历史数据导入



            if (arg.Equals("4"))
            {

                JObject records = JObject.Parse(Http.Delete("https://api.xiaoshouyi.com/rest/data/v2.0/xobjects/order/2818854141952201"));//审核状态 3
            }

        }
    }
}