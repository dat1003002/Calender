using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DRBRubberMaterial.Data;
using DRBRubberMaterial.Model;
using Microsoft.EntityFrameworkCore;
using System.IO.Ports;
using System.Timers;
using DevExpress.XtraSplashScreen;
using DRBRubberMaterial.UI;

namespace DRBRubberMaterial
{
    public partial class Home : DevExpress.XtraEditors.XtraForm
    {
        private SerialPort serialPort = null;
        private string buffer = "";
        private decimal currentWeight = 0;
        private decimal tolerancePercent = 5;
        private System.Timers.Timer checkConnectionTimer;
        private bool isBlinking = false;
        private DateTime lastReceivedTime = DateTime.Now;
        private const int ConnectionCheckIntervalMs = 5000;
        private const int NoDataTimeoutSeconds = 12;
        private bool hasEverConnected = false;
        private string scalePortName = "COM5";

        public Home()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.Load += Home_Load;
            this.FormClosing += Home_FormClosing;
            comboBoxEdit_RecipeNo.SelectedIndexChanged += comboBoxEdit_RecipeNo_SelectedIndexChanged;
            comboBoxEdit_Percent.SelectedIndexChanged += comboBoxEdit_Percent_SelectedIndexChanged;
            comboBoxEdit_Machine.SelectedIndexChanged += comboBoxEdit_Machine_SelectedIndexChanged;
            btn_close.MouseDoubleClick += btn_close_MouseDoubleClick;
            checkConnectionTimer = new System.Timers.Timer(ConnectionCheckIntervalMs);
            checkConnectionTimer.Elapsed += CheckConnectionTimer_Elapsed;
            checkConnectionTimer.AutoReset = true;
        }

        private async void Home_Load(object sender, EventArgs e)
        {
            DevExpress.XtraSplashScreen.IOverlaySplashScreenHandle handle = null;

            try
            {
                handle = DevExpress.XtraSplashScreen.SplashScreenManager.ShowOverlayForm(this);

                tolerancePercent = await GetTolerancePercentAsync();
                await LoadRecipeNoToComboBoxAsync();

                await Task.Run(() => AutoConnectScale());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (handle != null)
                    DevExpress.XtraSplashScreen.SplashScreenManager.CloseOverlayForm(handle);
            }

            checkConnectionTimer.Start();
        }


        private void Home_FormClosing(object sender, FormClosingEventArgs e)
        {
            checkConnectionTimer.Stop();
            CloseSerialPort();
        }

        private void AutoConnectScale()
        {
            this.Invoke(new Action(() =>
            {
                lb_TrongLuongThucTe.Text = "Đang kết nối COM5...";
            }));

            const string fixedPort = "COM5";   // ← Cố định ở đây

            if (TryConnect(fixedPort))
            {
                hasEverConnected = true;
                this.Invoke(new Action(() =>
                {
                    lb_TrongLuongThucTe.Text = "0.00 kg";
                    lb_TrongLuongThucTe.BackColor = System.Drawing.Color.Transparent;
                }));
            }
            else
            {
                this.Invoke(new Action(() =>
                {
                    lb_TrongLuongThucTe.Text = "Không kết nối được COM5";
                    lb_TrongLuongThucTe.BackColor = System.Drawing.Color.Orange;
                }));
            }
        }

        private bool TryConnect(string portName)
        {
            CloseSerialPort();
            serialPort = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One)
            {
                DtrEnable = true,
                RtsEnable = true,
                ReadTimeout = 1000,
                WriteTimeout = 1000,
                ReceivedBytesThreshold = 1
            };

            try
            {
                serialPort.Open();
                serialPort.DataReceived += SerialPort_DataReceived;
                lastReceivedTime = DateTime.Now;
                System.Threading.Thread.Sleep(1500);
                return serialPort.IsOpen;
            }
            catch
            {
                CloseSerialPort();
                return false;
            }
        }

        private void CloseSerialPort()
        {
            if (serialPort != null)
            {
                try
                {
                    if (serialPort.IsOpen)
                    {
                        serialPort.DataReceived -= SerialPort_DataReceived;
                        serialPort.Close();
                    }
                }
                catch { }
                finally
                {
                    serialPort.Dispose();
                    serialPort = null;
                }
            }
            buffer = "";
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                buffer += serialPort.ReadExisting();
                while (!string.IsNullOrEmpty(buffer) && (buffer.Contains("\r") || buffer.Contains("\n")))
                {
                    int index = buffer.IndexOfAny(new char[] { '\r', '\n' });
                    if (index < 0) break;

                    string line = buffer.Substring(0, index).Trim();
                    buffer = buffer.Substring(index + 1).TrimStart('\r', '\n');

                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string weightStr = new string(line.Where(c => char.IsDigit(c) || c == '.' || c == ',').ToArray());
                    if (string.IsNullOrWhiteSpace(weightStr)) continue;

                    weightStr = weightStr.Replace(',', '.');
                    if (decimal.TryParse(weightStr, out decimal weight))
                    {
                        decimal newWeight = Math.Round(weight, 2);
                        this.BeginInvoke(new Action(() =>
                        {
                            lb_TrongLuongThucTe.Text = newWeight.ToString("0.00") + " kg";
                            lb_TrongLuongThucTe.BackColor = System.Drawing.Color.Transparent;
                            isBlinking = false;
                            lastReceivedTime = DateTime.Now;

                            if (Math.Abs(newWeight - currentWeight) > 0.01m)
                            {
                                currentWeight = newWeight;
                            }
                            UpdateStatusSync();
                        }));
                    }
                }
            }
            catch { }
        }

        private void CheckConnectionTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            this.Invoke(new Action(() =>
            {
                if (serialPort == null || !serialPort.IsOpen)
                {
                    if (hasEverConnected)
                    {
                        HandleDisconnection();
                    }
                    return;
                }

                if (lb_TrongLuongThucTe.Text == "Mất kết nối")
                {
                    lb_TrongLuongThucTe.Text = "0.00 kg";
                    lb_TrongLuongThucTe.BackColor = System.Drawing.Color.Transparent;
                    isBlinking = false;
                }
            }));
        }

        private void HandleDisconnection()
        {
            if (isBlinking) return;

            CloseSerialPort();
            this.Invoke(new Action(() =>
            {
                lb_TrongLuongThucTe.Text = "Mất kết nối";
                lb_TrongLuongThucTe.BackColor = System.Drawing.Color.Red;
                isBlinking = true;
                StartBlinking();
                UpdateStatusSync();
            }));
        }

        private void StartBlinking()
        {
            if (!isBlinking) return;

            lb_TrongLuongThucTe.BackColor = (lb_TrongLuongThucTe.BackColor == System.Drawing.Color.Red)
                ? System.Drawing.Color.Transparent
                : System.Drawing.Color.Red;

            System.Windows.Forms.Timer blinkTimer = new System.Windows.Forms.Timer { Interval = 500 };
            blinkTimer.Tick += (s, ev) =>
            {
                blinkTimer.Stop();
                StartBlinking();
            };
            blinkTimer.Start();
        }

        private async Task LoadRecipeNoToComboBoxAsync()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var recipeList = await context.Materials
                        .AsNoTracking()
                        .Select(m => m.RecipeNo)
                        .Distinct()
                        .OrderBy(r => r)
                        .ToListAsync();

                    comboBoxEdit_RecipeNo.Properties.BeginUpdate();
                    comboBoxEdit_RecipeNo.Properties.Items.Clear();
                    comboBoxEdit_RecipeNo.Properties.Items.AddRange(recipeList);
                    comboBoxEdit_RecipeNo.Properties.EndUpdate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void comboBoxEdit_RecipeNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxEdit_RecipeNo.SelectedItem == null) return;

            string recipe = comboBoxEdit_RecipeNo.SelectedItem.ToString();

            try
            {
                using (var context = new AppDbContext())
                {
                    var data = await context.Materials
                        .AsNoTracking()
                        .Where(m => m.RecipeNo == recipe)
                        .Select(m => new
                        {
                            m.CompoundInfo,
                            m.Percent1,
                            m.Content1,
                            m.Percent2,
                            m.Content2,
                            m.Percent3,
                            m.Content3,
                            m.Percent4,
                            m.Content4,
                            m.Percent5,
                            m.Content5
                        })
                        .FirstOrDefaultAsync();

                    if (data == null)
                    {
                        ClearAllLabels();
                        return;
                    }

                    lb_CompoundInfo.Text = data.CompoundInfo ?? "";
                    lb_Percent1.Text = data.Percent1 ?? "";
                    lb_Content1.Text = FormatContent(data.Content1);
                    lbPercent2.Text = data.Percent2 ?? "";
                    lb_Content2.Text = FormatContent(data.Content2);
                    lb_Percent3.Text = data.Percent3 ?? "";
                    lb_Content3.Text = FormatContent(data.Content3);
                    lb_Percent4.Text = data.Percent4 ?? "";
                    lb_Content4.Text = FormatContent(data.Content4);
                    lb_Percent5.Text = data.Percent5 ?? "";
                    lb_Content5.Text = FormatContent(data.Content5);

                    await LoadPercentToComboBoxAsync(data);
                }
                await LoadMachineWeightsAsync(recipe);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            UpdateStatusSync();
        }

        private async void comboBoxEdit_Percent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxEdit_Percent.SelectedItem == null) return;

            string selectedPercent = comboBoxEdit_Percent.SelectedItem.ToString();
            string currentRecipe = comboBoxEdit_RecipeNo.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(currentRecipe)) return;

            try
            {
                using (var context = new AppDbContext())
                {
                    var materialData = await context.Materials
                        .AsNoTracking()
                        .Where(m => m.RecipeNo == currentRecipe)
                        .Select(m => new
                        {
                            m.CompoundInfo,
                            m.Percent1,
                            m.Content1,
                            m.Percent2,
                            m.Content2,
                            m.Percent3,
                            m.Content3,
                            m.Percent4,
                            m.Content4,
                            m.Percent5,
                            m.Content5
                        })
                        .FirstOrDefaultAsync();

                    if (materialData == null)
                    {
                        lb_PercentCompoundInfo.Text = "";
                        lb_WeightCSTL.Text = "";
                        lb_Weighthangnguyen.Text = "";
                        return;
                    }

                    var compoundInfo = await context.Materials
                        .AsNoTracking()
                        .Where(m => m.RecipeNo == selectedPercent)
                        .Select(m => m.CompoundInfo)
                        .FirstOrDefaultAsync();

                    lb_PercentCompoundInfo.Text = compoundInfo ?? "";
                    await LoadMachineWeightsAsync(selectedPercent);

                    if (comboBoxEdit_Machine.SelectedItem != null)
                    {
                        await CalculateAndDisplayWeightsAsync(currentRecipe, selectedPercent, materialData, comboBoxEdit_Machine.SelectedItem.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                lb_PercentCompoundInfo.Text = "";
                lb_WeightCSTL.Text = "";
                lb_Weighthangnguyen.Text = "";
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            HighlightSelectedPercent(selectedPercent);
            UpdateStatusSync();
        }

        private async void comboBoxEdit_Machine_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxEdit_Machine.SelectedItem == null) return;

            string selectedMachine = comboBoxEdit_Machine.SelectedItem.ToString();
            string currentRecipe = comboBoxEdit_RecipeNo.SelectedItem?.ToString();
            string selectedPercent = comboBoxEdit_Percent.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(currentRecipe) || string.IsNullOrEmpty(selectedPercent)) return;

            try
            {
                using (var context = new AppDbContext())
                {
                    var materialData = await context.Materials
                        .AsNoTracking()
                        .Where(m => m.RecipeNo == currentRecipe)
                        .Select(m => new
                        {
                            m.Percent1,
                            m.Content1,
                            m.Percent2,
                            m.Content2,
                            m.Percent3,
                            m.Content3,
                            m.Percent4,
                            m.Content4,
                            m.Percent5,
                            m.Content5
                        })
                        .FirstOrDefaultAsync();

                    if (materialData != null)
                    {
                        await CalculateAndDisplayWeightsAsync(currentRecipe, selectedPercent, materialData, selectedMachine);
                    }
                }
            }
            catch
            {
                lb_WeightCSTL.Text = "";
                lb_Weighthangnguyen.Text = "";
            }
            UpdateStatusSync();
        }

        private async Task CalculateAndDisplayWeightsAsync(string recipe, string selectedPercent, dynamic materialData, string selectedMachine)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var weightData = await context.MaterialWeights
                        .AsNoTracking()
                        .Where(w => w.RecipeNo == selectedPercent)
                        .Select(w => new { w.WeightMachine1, w.WeightMachine2, w.WeightPerSheet, w.WeightRemixPerSheet })
                        .FirstOrDefaultAsync();

                    if (weightData == null)
                    {
                        ClearWeightLabels();
                        return;
                    }

                    decimal? baseWeight = null;
                    if (selectedMachine.Contains("BB #1-#2"))
                        baseWeight = weightData.WeightMachine1;
                    else if (selectedMachine.Contains("BB #3"))
                        baseWeight = weightData.WeightMachine2;

                    if (!baseWeight.HasValue || baseWeight.Value <= 0)
                    {
                        ClearWeightLabels();
                        return;
                    }

                    lb_Weight.Text = Math.Floor(baseWeight.Value).ToString() + " kg";

                    decimal? contentPercent = null;
                    if (selectedPercent == materialData.Percent1) contentPercent = materialData.Content1;
                    else if (selectedPercent == materialData.Percent2) contentPercent = materialData.Content2;
                    else if (selectedPercent == materialData.Percent3) contentPercent = materialData.Content3;
                    else if (selectedPercent == materialData.Percent4) contentPercent = materialData.Content4;
                    else if (selectedPercent == materialData.Percent5) contentPercent = materialData.Content5;

                    decimal rate = (contentPercent.HasValue && contentPercent.Value > 0) ? contentPercent.Value / 100m : 0m;
                    decimal cstl = baseWeight.Value * rate;

                    int baseKg = (int)Math.Floor(baseWeight.Value);
                    int cstlKg = (int)Math.Floor(cstl);
                    int hangKg = baseKg - cstlKg;

                    lb_WeightCSTL.Text = cstlKg.ToString() + " kg";
                    lb_Weighthangnguyen.Text = hangKg.ToString() + " kg";

                    decimal perSheet = weightData.WeightPerSheet ?? 0;
                    if (perSheet > 0)
                    {
                        decimal soTam = Math.Round(baseWeight.Value / perSheet);
                        lb_khoiluongtam.Text = soTam.ToString("0") + " Tấm";

                        decimal remixPerSheet = weightData.WeightRemixPerSheet ?? 0;
                        if (remixPerSheet > 0)
                        {
                            decimal soTamCSTL = Math.Round((decimal)cstlKg / remixPerSheet);
                            decimal soTamHangNguyen = soTam - soTamCSTL;

                            lb_khoiluongtamcstl.Text = soTamCSTL.ToString("0") + " Tấm";
                            lb_khoiluongtamhangnguyen.Text = soTamHangNguyen.ToString("0") + " Tấm";
                        }
                        else
                        {
                            lb_khoiluongtamcstl.Text = "";
                            lb_khoiluongtamhangnguyen.Text = "";
                        }
                    }
                    else
                    {
                        lb_khoiluongtam.Text = "";
                        lb_khoiluongtamcstl.Text = "";
                        lb_khoiluongtamhangnguyen.Text = "";
                    }
                }
            }
            catch
            {
                ClearWeightLabels();
            }
        }

        private void ClearWeightLabels()
        {
            lb_Weight.Text = "";
            lb_WeightCSTL.Text = "";
            lb_Weighthangnguyen.Text = "";
            lb_khoiluongtam.Text = "";
            lb_khoiluongtamcstl.Text = "";
            lb_khoiluongtamhangnguyen.Text = "";
        }

        private void HighlightSelectedPercent(string selectedPercent)
        {
            lb_Percent1.BackColor = lb_Content1.BackColor = System.Drawing.Color.Transparent;
            lbPercent2.BackColor = lb_Content2.BackColor = System.Drawing.Color.Transparent;
            lb_Percent3.BackColor = lb_Content3.BackColor = System.Drawing.Color.Transparent;
            lb_Percent4.BackColor = lb_Content4.BackColor = System.Drawing.Color.Transparent;
            lb_Percent5.BackColor = lb_Content5.BackColor = System.Drawing.Color.Transparent;

            if (lb_Percent1.Text == selectedPercent)
                lb_Percent1.BackColor = lb_Content1.BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
            else if (lbPercent2.Text == selectedPercent)
                lbPercent2.BackColor = lb_Content2.BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
            else if (lb_Percent3.Text == selectedPercent)
                lb_Percent3.BackColor = lb_Content3.BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
            else if (lb_Percent4.Text == selectedPercent)
                lb_Percent4.BackColor = lb_Content4.BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
            else if (lb_Percent5.Text == selectedPercent)
                lb_Percent5.BackColor = lb_Content5.BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
        }

        private async Task LoadPercentToComboBoxAsync(dynamic data)
        {
            comboBoxEdit_Percent.Properties.BeginUpdate();
            comboBoxEdit_Percent.Properties.Items.Clear();

            if (data != null)
            {
                var percentList = new[]
                {
                    data.Percent1, data.Percent2, data.Percent3,
                    data.Percent4, data.Percent5
                }
                .Where(p => !string.IsNullOrWhiteSpace(p) &&
                           !p.Trim().Equals("Disposal", StringComparison.OrdinalIgnoreCase))
                .ToList();

                comboBoxEdit_Percent.Properties.Items.AddRange(percentList);
            }

            comboBoxEdit_Percent.Properties.EndUpdate();

            if (comboBoxEdit_Percent.Properties.Items.Count > 0)
                comboBoxEdit_Percent.SelectedIndex = 0;
        }

        private async Task LoadMachineWeightsAsync(string recipeForWeight)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var weight = await context.MaterialWeights
                        .AsNoTracking()
                        .Where(w => w.RecipeNo == recipeForWeight)
                        .Select(w => new { w.WeightMachine1, w.WeightMachine2 })
                        .FirstOrDefaultAsync();

                    comboBoxEdit_Machine.Properties.BeginUpdate();
                    comboBoxEdit_Machine.Properties.Items.Clear();

                    if (weight != null)
                    {
                        if (weight.WeightMachine1.HasValue && weight.WeightMachine1.Value > 0)
                            comboBoxEdit_Machine.Properties.Items.Add("BB #1-#2");
                        if (weight.WeightMachine2.HasValue && weight.WeightMachine2.Value > 0)
                            comboBoxEdit_Machine.Properties.Items.Add("BB #3");
                    }

                    comboBoxEdit_Machine.Properties.EndUpdate();

                    if (comboBoxEdit_Machine.Properties.Items.Count > 0)
                        comboBoxEdit_Machine.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatContent(decimal? content)
        {
            return content.HasValue ? content.Value.ToString("0.##") + " %" : "";
        }

        private void ClearAllLabels()
        {
            lb_CompoundInfo.Text = "";
            lb_Percent1.Text = lb_Content1.Text = "";
            lbPercent2.Text = lb_Content2.Text = "";
            lb_Percent3.Text = lb_Content3.Text = "";
            lb_Percent4.Text = lb_Content4.Text = "";
            lb_Percent5.Text = lb_Content5.Text = "";
            lb_PercentCompoundInfo.Text = "";
            ClearWeightLabels();
        }

        public async Task RefreshRecipeComboBoxAsync()
        {
            await LoadRecipeNoToComboBoxAsync();
        }

        private void btn_setup_Click(object sender, EventArgs e)
        {
            string inputPassword = Microsoft.VisualBasic.Interaction.InputBox(
                "Vui lòng nhập mật khẩu để mở phần thiết lập Material:",
                "Xác thực quyền truy cập",
                "",
                -1, -1);

            if (string.IsNullOrEmpty(inputPassword))
            {
                return;
            }

            if (inputPassword != "admin123")
            {
                MessageBox.Show("Mật khẩu không đúng.\n\nVui lòng thử lại.",
                                "Từ chối truy cập",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            var existingForm = Application.OpenForms.OfType<UI.Material>().FirstOrDefault();
            if (existingForm == null)
            {
                UI.Material materialForm = new UI.Material();
                materialForm.FormClosed += async (s, args) =>
                {
                    await RefreshRecipeComboBoxAsync();
                };
                materialForm.Show();
            }
            else
            {
                if (existingForm.WindowState == FormWindowState.Minimized)
                    existingForm.WindowState = FormWindowState.Normal;

                existingForm.Activate();
                existingForm.BringToFront();
            }
        }
        private decimal GetDecimalFromLabel(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0m;
            var clean = text.Replace(" kg", "").Replace("%", "").Trim();
            return decimal.TryParse(clean, out decimal val) ? val : 0m;
        }

        private int GetIntFromLabel(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            var clean = text.Replace(" Tấm", "").Trim();
            return int.TryParse(clean, out int val) ? val : 0;
        }

        private decimal GetSelectedContentValue()
        {
            string selectedPercent = comboBoxEdit_Percent.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedPercent)) return 0m;

            if (lb_Percent1.Text == selectedPercent)
                return GetDecimalFromLabel(lb_Content1.Text);

            if (lbPercent2.Text == selectedPercent)
                return GetDecimalFromLabel(lb_Content2.Text);

            if (lb_Percent3.Text == selectedPercent)
                return GetDecimalFromLabel(lb_Content3.Text);

            if (lb_Percent4.Text == selectedPercent)
                return GetDecimalFromLabel(lb_Content4.Text);

            if (lb_Percent5.Text == selectedPercent)
                return GetDecimalFromLabel(lb_Content5.Text);

            return 0m;
        }

        private async Task<decimal> GetTolerancePercentAsync()
        {
            using (var context = new AppDbContext())
            {
                var setting = await context.Settings.AsNoTracking().FirstOrDefaultAsync();
                if (setting == null)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu Setting. Vui lòng kiểm tra bảng Setting trong cơ sở dữ liệu.",
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 5;
                }
                return setting.TolerancePercent;
            }
        }

        private void UpdateStatusSync()
        {
            if (lb_TrongLuongThucTe.Text == "Mất kết nối" || lb_TrongLuongThucTe.Text.Contains("Mất kết nối"))
            {
                lb_status.Text = "MẤT KẾT NỐI";
                lb_status.BackColor = System.Drawing.Color.OrangeRed;
                lb_status.ForeColor = System.Drawing.Color.White;
                btn_save.Enabled = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(lb_WeightCSTL.Text) ||
                string.IsNullOrWhiteSpace(lb_TrongLuongThucTe.Text) ||
                lb_TrongLuongThucTe.Text == "0.00 kg")
            {
                lb_status.Text = "";
                lb_status.BackColor = System.Drawing.Color.Transparent;
                btn_save.Enabled = false;
                return;
            }

            decimal targetCSTL = GetDecimalFromLabel(lb_WeightCSTL.Text);
            decimal actualWeight = GetDecimalFromLabel(lb_TrongLuongThucTe.Text);

            if (targetCSTL <= 0)
            {
                lb_status.Text = "NG";
                lb_status.BackColor = System.Drawing.Color.Red;
                btn_save.Enabled = false;
                return;
            }

            decimal differencePercent = Math.Abs(actualWeight - targetCSTL) / targetCSTL * 100;

            if (differencePercent <= tolerancePercent)
            {
                lb_status.Text = "OK";
                lb_status.BackColor = System.Drawing.Color.LimeGreen;
                lb_status.ForeColor = System.Drawing.Color.Black;
                btn_save.Enabled = true;
            }
            else
            {
                lb_status.Text = "NG";
                lb_status.BackColor = System.Drawing.Color.Red;
                lb_status.ForeColor = System.Drawing.Color.White;
                btn_save.Enabled = false;
            }
        }

        private void btn_close_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Close();
            }
        }

        private void btn_connect_Click(object sender, EventArgs e)
        {
            CloseSerialPort();
            isBlinking = false;
            lb_TrongLuongThucTe.BackColor = System.Drawing.Color.Transparent;
            lb_TrongLuongThucTe.Text = "Đang kết nối...";

            string[] ports = SerialPort.GetPortNames();
            if (ports.Length == 0)
            {
                MessageBox.Show("Không tìm thấy cổng COM nào trên máy tính.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lb_TrongLuongThucTe.Text = "Mất kết nối";
                UpdateStatusSync();
                return;
            }

            bool isConnected = false;
            string connectedPort = "";

            foreach (string portName in ports)
            {
                if (TryConnect(portName))
                {
                    isConnected = true;
                    connectedPort = portName;
                    break;
                }
            }

            if (isConnected)
            {
                MessageBox.Show($"Kết nối cân thành công qua cổng {connectedPort}",
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lb_TrongLuongThucTe.Text = "0.00 kg";
                lb_TrongLuongThucTe.BackColor = System.Drawing.Color.Transparent;
                isBlinking = false;
                hasEverConnected = true;
                lastReceivedTime = DateTime.Now;
                checkConnectionTimer.Stop();
                checkConnectionTimer.Start();
                UpdateStatusSync();
            }
            else
            {
                MessageBox.Show("Kết nối cân không thành công.\nVui lòng kiểm tra:\n- Cân đã bật nguồn chưa?\n- Cáp kết nối có chắc chắn không?",
                                "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lb_TrongLuongThucTe.Text = "Mất kết nối";
                isBlinking = true;
                StartBlinking();
                UpdateStatusSync();
            }
        }

        private async void btn_save_Click(object sender, EventArgs e)
        {
            if (comboBoxEdit_RecipeNo.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Recipe No!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lb_status.Text == "NG" || lb_status.Text == "MẤT KẾT NỐI")
            {
                MessageBox.Show("Không thể lưu dữ liệu vì trạng thái không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal selectedContent = GetSelectedContentValue();

            try
            {
                using (var context = new AppDbContext())
                {
                    var history = new MaterialHistory
                    {
                        RecipeNoHangCanXuLy = comboBoxEdit_RecipeNo.SelectedItem.ToString(),
                        CompoundInfoHangCanXuLy = lb_CompoundInfo.Text ?? "",
                        RecipeNoHangDangSanXuat = comboBoxEdit_Percent.SelectedItem?.ToString() ?? "",
                        CompoundInfoHangDangSanXuat = lb_PercentCompoundInfo.Text ?? "",
                        MayDangSanXuat = comboBoxEdit_Machine.SelectedItem?.ToString() ?? "",
                        TrongLuong = GetDecimalFromLabel(lb_Weight.Text),
                        TrongLuongHangNguyen = GetDecimalFromLabel(lb_Weighthangnguyen.Text),
                        TrongLuongCSTL = GetDecimalFromLabel(lb_WeightCSTL.Text),
                        TrongLuongThucTe = GetDecimalFromLabel(lb_TrongLuongThucTe.Text),
                        SoLuongTamTieuChuan = GetIntFromLabel(lb_khoiluongtam.Text),
                        SoLuongTamCaoSuTron = GetIntFromLabel(lb_khoiluongtamhangnguyen.Text),
                        SoLuongTamCaoSuTronLai = GetIntFromLabel(lb_khoiluongtamcstl.Text),
                        Content = selectedContent,
                        TrangThai = lb_status.Text ?? "OK",
                        CreatedDate = DateTime.Now
                    };

                    context.MaterialHistories.Add(history);
                    await context.SaveChangesAsync();
                    MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_history_Click(object sender, EventArgs e)
        {
            try
            {
                using (var historyForm = new History())
                {
                    historyForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở lịch sử: {ex.Message}",
                               "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}