using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ReadQRCodeFromScanner;

namespace thinger.HeatingControlProject
{
    public class SqlDataService
    {
        //定时存储
        //1.先得到数据对象 2.写增改删语句，调用SqlHelper类方法执行增改删 3.连接数据库调用SqlCommand类对象执行增改删
        public int AddQRCodeData(QRCodeData data)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("insert into Scandata(InsertTime, ScandataString)");
            stringBuilder.Append(" values(@InsertTime, @ScandataString)");
            SqlParameter[] sqlParameter = new SqlParameter[]
            {
                new SqlParameter("@InsertTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                new SqlParameter("@ScandataString", data.ScandataString),
            };
            return SqlHelper.ExecuteNonQuery(stringBuilder.ToString(), sqlParameter);
        }

        /// <summary>
        /// 根据时间段查询历史数据
        /// </summary>
        /// <param name="start"></param>
        /// <param name="stop"></param>
        /// <returns></returns>
        public DataSet GetActualDataByTime(DateTime start, DateTime stop)
        {
            string sql = "select InsertTime, ScandataString from Scandata ";
            sql += "where InsertTime between @start and @stop";
            SqlParameter[] sqlParameter = new SqlParameter[]
            {
                new SqlParameter("@start", start),
                new SqlParameter("@stop", stop),
            };
            return SqlHelper.GetDataSet(sql, null, sqlParameter);
        }

        //查询显示所有的用户对象数据
        public List<QRCodeData> GetAdminList()
        {
            string sql = "select InsertTime, ScandataString from Scandata";
            SqlDataReader reader = SqlHelper.ExecuteReader(sql);
            List<QRCodeData> QRCodeData = new List<QRCodeData>();
            while (reader.Read())
            {
                QRCodeData.Add(new QRCodeData()
                {
                    InsertTime = Convert.ToDateTime( reader["InsertTime"]),
                    ScandataString = reader["ScandataString"].ToString()
                });
            }
            reader.Close();
            return QRCodeData;
        }
    }
}
