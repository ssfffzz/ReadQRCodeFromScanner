using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using thinger.HeatingControlProject;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace ReadQRCodeFromScanner
{
    public partial class FrmMain : Form
    {
        #region 无边框拖动 
        private Point mPoint;
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            mPoint = new Point(e.X, e.Y);
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(this.Location.X + e.X - mPoint.X, this.Location.Y + e.Y - mPoint.Y);
            }
        }
        #endregion

        private string barcode = string.Empty; // 用于累积扫描的字符
        public FrmMain()
        {
            InitializeComponent();
            //将KeyPreview设置为true，以便窗体在控件之前接收键盘事件
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
        }

        #region 关闭主界面
        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("感谢使用本系统，期待再次使用！", "系统提示",MessageBoxButtons.OKCancel,MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                
            }
            else
            {
                e.Cancel = true; // 取消关闭
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        private DateTime lastTime = DateTime.Now;
        private SqlDataService sqlDataService = new SqlDataService();
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // 如果按下的是回车键，则处理扫描到的条码
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrEmpty(barcode))
                {
                    // 这里处理扫描到的条码，例如显示在文本框中或进行其他操作
                    txtQRCode.Text = barcode;
                    try
                    {
                        QRCodeData codeData = GetQRCodeData();

                        //计算一下时间间隔
                        int timeSpan = DateTime.Now.Second - lastTime.Second;
                        //if (timeSpan == 1 || timeSpan == -59)
                        //{
                        //}
                        sqlDataService.AddQRCodeData(codeData);//                                                
                        lastTime = DateTime.Now;//更新上一次记录时间
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("读取数据中断" + ex.Message);
                    }
                    txtQRCode.SelectionStart = 0;
                    e.SuppressKeyPress = true;
                    // 处理完条码后清空，准备下一次扫描
                    barcode = string.Empty;              
                }
            }
            else
            {
                // 如果不是回车键，则将按键对应的字符累加到条码字符串中
                // 注意：这里需要将KeyCode转换为字符，但注意Shift等修饰键的影响
                // 简单的处理方式，但可能不适用于所有情况，特别是非字母数字字符
                char c = (char)e.KeyCode;
                if (char.IsLetterOrDigit(c) || char.IsPunctuation(c) || char.IsSymbol(c) || c == ' ')
                {
                    barcode += c;
                }               
                // 注意：对于需要区分大小写的情况，可能需要处理Shift键状态
                // 这里只是一个简单示例，实际应用中可能需要更复杂的处理
            }
        }

        /// <summary>
        /// 读取扫码枪数据
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public QRCodeData GetQRCodeData()
        {
            try
            {
                if (this.txtQRCode.Text != null)
                {
                    //存储数据
                    QRCodeData QRCode = new QRCodeData();
                    QRCode.ScandataString = this.txtQRCode.Text;
                    return QRCode;
                }
                else
                    throw new Exception("二维码读取不正确");
            }
            catch (Exception ex)
            {
                throw new Exception("读取二维码失败失败" + ex.Message);

            }
        }

        //打开历史查询界面
        private void btnQuery_Click(object sender, EventArgs e)
        {
            FrmHistoryQuery frmHistoryQuery = new FrmHistoryQuery();
            frmHistoryQuery.ShowDialog();
        }


    }
}
