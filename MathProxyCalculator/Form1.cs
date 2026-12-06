using System;
using System.Drawing;
using System.Windows.Forms;

namespace MathProxyCalculator
{
    public partial class MainForm : Form
    {
        private readonly IMath calculator;
        private readonly MathProxy proxy;

        private TextBox txtX = null!;
        private TextBox txtY = null!;
        private TextBox txtResult = null!;
        private Label lblValidation = null!;
        private Label lblInitState = null!;

        public MainForm()
        {
            InitializeComponent();
            proxy = new MathProxy();
            calculator = proxy;
            InitializeCustomUI();
            UpdateInitStatus();
        }

        private void InitializeCustomUI()
        {
            Text = "Патерн Proxy: Математичний калькулятор із перевіркою даних";
            Size = new Size(560, 440);
            MinimumSize = new Size(560, 440);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Font boldFont = new Font("Arial", 10f, FontStyle.Bold);
            Font inputFont = new Font("Consolas", 11.5f);

            GroupBox grpInput = new GroupBox()
            {
                Text = "Вхідні дані",
                Location = new Point(16, 14),
                Size = new Size(512, 98)
            };

            Label lblX = new Label() { Text = "Число X:", Location = new Point(16, 30), AutoSize = true, Font = boldFont };
            txtX = new TextBox() { Location = new Point(105, 26), Width = 385, Font = inputFont };

            Label lblY = new Label() { Text = "Число Y:", Location = new Point(16, 64), AutoSize = true, Font = boldFont };
            txtY = new TextBox() { Location = new Point(105, 60), Width = 385, Font = inputFont };

            grpInput.Controls.AddRange(new Control[] { lblX, txtX, lblY, txtY });

            GroupBox grpOps = new GroupBox()
            {
                Text = "Операції (через MathProxy)",
                Location = new Point(16, 122),
                Size = new Size(512, 122)
            };

            Button btnAdd = new Button() { Text = "X + Y", Location = new Point(16, 26), Size = new Size(112, 38), Font = boldFont };
            btnAdd.Click += (s, e) => ExecuteBinaryOp("+");

            Button btnSub = new Button() { Text = "X - Y", Location = new Point(138, 26), Size = new Size(112, 38), Font = boldFont };
            btnSub.Click += (s, e) => ExecuteBinaryOp("-");

            Button btnMul = new Button() { Text = "X × Y", Location = new Point(260, 26), Size = new Size(112, 38), Font = boldFont };
            btnMul.Click += (s, e) => ExecuteBinaryOp("*");

            Button btnDiv = new Button() { Text = "X ÷ Y", Location = new Point(382, 26), Size = new Size(112, 38), Font = boldFont };
            btnDiv.Click += (s, e) => ExecuteBinaryOp("/");

            Button btnPow = new Button() { Text = "X ^ Y", Location = new Point(16, 72), Size = new Size(112, 38), Font = boldFont };
            btnPow.Click += (s, e) => ExecuteBinaryOp("^");

            Button btnSqrt = new Button() { Text = "√X", Location = new Point(138, 72), Size = new Size(112, 38), Font = boldFont };
            btnSqrt.Click += (s, e) => ExecuteUnaryOp("sqrt");

            Button btnLog = new Button() { Text = "lg(X)", Location = new Point(260, 72), Size = new Size(112, 38), Font = boldFont };
            btnLog.Click += (s, e) => ExecuteUnaryOp("log");

            Button btnClear = new Button() { Text = "Очистити", Location = new Point(382, 72), Size = new Size(112, 38) };
            btnClear.Click += BtnClear_Click;

            grpOps.Controls.AddRange(new Control[] { btnAdd, btnSub, btnMul, btnDiv, btnPow, btnSqrt, btnLog, btnClear });

            GroupBox grpResult = new GroupBox()
            {
                Text = "Результат та перевірка вхідних даних",
                Location = new Point(16, 254),
                Size = new Size(512, 110)
            };

            txtResult = new TextBox()
            {
                Location = new Point(16, 26),
                Width = 478,
                ReadOnly = true,
                Font = new Font("Consolas", 12f, FontStyle.Bold),
                BackColor = Color.White
            };

            lblValidation = new Label()
            {
                Location = new Point(16, 62),
                Size = new Size(478, 38),
                Font = new Font("Arial", 9.5f, FontStyle.Regular),
                Text = "Введіть числа та оберіть операцію."
            };

            grpResult.Controls.AddRange(new Control[] { txtResult, lblValidation });

            lblInitState = new Label()
            {
                Location = new Point(18, 374),
                AutoSize = true,
                Font = new Font("Arial", 9f, FontStyle.Italic),
                ForeColor = Color.DimGray
            };

            Controls.AddRange(new Control[] { grpInput, grpOps, grpResult, lblInitState });
        }

        public void ExecuteBinaryOp(string op)
        {
            try
            {
                double x = proxy.ParseInput(txtX.Text, "X");
                double y = proxy.ParseInput(txtY.Text, "Y");

                double res = op switch
                {
                    "+" => calculator.Add(x, y),
                    "-" => calculator.Sub(x, y),
                    "*" => calculator.Mul(x, y),
                    "/" => calculator.Div(x, y),
                    "^" => calculator.Pow(x, y),
                    _ => throw new InvalidOperationException("Невідома операція.")
                };

                string symbol = op == "*" ? "×" : op == "/" ? "÷" : op;
                ShowResult($"{x} {symbol} {y} = {res:G10}", isError: false);
            }
            catch (Exception ex)
            {
                ShowResult(ex.Message, isError: true);
            }
            finally
            {
                UpdateInitStatus();
            }
        }

        public void ExecuteUnaryOp(string op)
        {
            try
            {
                double x = proxy.ParseInput(txtX.Text, "X");

                double res = op switch
                {
                    "sqrt" => calculator.Sqrt(x),
                    "log" => calculator.Log(x),
                    _ => throw new InvalidOperationException("Невідома операція.")
                };

                string expr = op == "sqrt" ? $"√({x})" : $"lg({x})";
                ShowResult($"{expr} = {res:G10}", isError: false);
            }
            catch (Exception ex)
            {
                ShowResult(ex.Message, isError: true);
            }
            finally
            {
                UpdateInitStatus();
            }
        }

        public void ShowResult(string text, bool isError = false)
        {
            if (isError)
            {
                txtResult.Text = "Помилка";
                txtResult.ForeColor = Color.Firebrick;
                lblValidation.Text = $"Перевірка Proxy: {text}";
                lblValidation.ForeColor = Color.Firebrick;
            }
            else
            {
                txtResult.Text = text;
                txtResult.ForeColor = Color.DarkGreen;
                lblValidation.Text = "Перевірка Proxy пройдена успішно.";
                lblValidation.ForeColor = Color.DarkGreen;
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtX.Clear();
            txtY.Clear();
            txtResult.Clear();
            lblValidation.Text = "Введіть числа та оберіть операцію.";
            lblValidation.ForeColor = SystemColors.ControlText;
            txtX.Focus();
        }

        private void UpdateInitStatus()
        {
            lblInitState.Text = proxy.IsRealMathInitialized
                ? "Стан RealMath: ініціалізовано (створено при першому коректному запиті)"
                : "Стан RealMath: ще не створено (лінива ініціалізація)";
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            ClientSize = new Size(545, 402);
            Name = "MainForm";
            Text = "Math Proxy Calculator";
            ResumeLayout(false);
        }
    }
}
