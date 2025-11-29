using System;
using System.Windows.Forms;

namespace lab10
{
    public partial class Form1 : Form
    {
        // Розмірність системи
        int N = 3;

        // Масиви для методу Ньютона (індекси 1..N, 0 не використовуємо)
        double[,] Ja = new double[4, 4]; // матриця Якобі
        double[] X0 = new double[4];     // вектор початкових умов
        double[] X = new double[4];      // поточний вектор наближення
        double[] F = new double[4];      // вектор лівих частин системи F(X)
        double[] Dx = new double[4];     // вектор нев'язки Δx
        double[] Fp = new double[4];     // проміжний вектор F(X+Q)

        public Form1()
        {
            InitializeComponent();
        }

        // =========================
        // 1. Метод FM – обчислення F(X)
        // =========================
        // Тестова система з методички:
        // f1(x1,x2,x3) = x1 + e^(x1-1) + (x2 + x3)^2 - 27 = 0
        // f2(x1,x2,x3) = x1 * e^(x2-2) + x3^2 - 10 = 0
        // f3(x1,x2,x3) = x3 + sin(x2-2) + x2^2 - 7 = 0
        public void FM(double[] X, ref double[] f)
        {
            f[1] = X[1] + Math.Exp(X[1] - 1.0) + (X[2] + X[3]) * (X[2] + X[3]) - 27.0;
            f[2] = X[1] * Math.Exp(X[2] - 2.0) + X[3] * X[3] - 10.0;
            f[3] = X[3] + Math.Sin(X[2] - 2.0) + X[2] * X[2] - 7.0;
        }

        // =========================
        // 2. Чисельне обчислення матриці Якобі
        // =========================
        public double[,] Jacob(double[] X)
        {
            int i, j;
            double Q = 0.000001;   // малий приріст змінної

            // F(X) без збурення
            FM(X, ref F);

            for (j = 1; j <= N; j++)
            {
                // збурюємо j-ту компоненту X
                X[j] = X[j] + Q;
                FM(X, ref Fp);

                // частинні похідні df_i/dx_j ≈ (F_i(X+Qe_j) - F_i(X)) / Q
                for (i = 1; i <= N; i++)
                    Ja[i, j] = (Fp[i] - F[i]) / Q;

                // повертаємо X[j]
                X[j] = X[j] - Q;
            }

            return Ja;
        }

        // =========================
        // 3. Метод Гауса для розв'язання Ja * Dx = F
        // =========================
        // Увага: працюємо з індексами 1..N
        public void GAUSS(double[,] A, double[] b, ref double[] x, int n)
        {
            int i, j, k, imax;
            double max, temp, factor;

            // Прямий хід з частковим вибором головного елемента
            for (k = 1; k <= n - 1; k++)
            {
                // пошук піводрядка
                imax = k;
                max = Math.Abs(A[k, k]);
                for (i = k + 1; i <= n; i++)
                {
                    if (Math.Abs(A[i, k]) > max)
                    {
                        max = Math.Abs(A[i, k]);
                        imax = i;
                    }
                }

                // перестановка рядків A та b
                if (imax != k)
                {
                    for (j = k; j <= n; j++)
                    {
                        temp = A[k, j];
                        A[k, j] = A[imax, j];
                        A[imax, j] = temp;
                    }

                    temp = b[k];
                    b[k] = b[imax];
                    b[imax] = temp;
                }

                // занулення елементів під діагоналлю
                for (i = k + 1; i <= n; i++)
                {
                    if (Math.Abs(A[k, k]) < 1e-15)
                        continue; // захист від ділення на 0

                    factor = A[i, k] / A[k, k];
                    for (j = k; j <= n; j++)
                        A[i, j] -= factor * A[k, j];

                    b[i] -= factor * b[k];
                }
            }

            // Зворотній хід
            for (i = n; i >= 1; i--)
            {
                double sum = 0.0;
                for (j = i + 1; j <= n; j++)
                    sum += A[i, j] * x[j];

                x[i] = (b[i] - sum) / A[i, i];
            }
        }

        // =========================
        // 4. Допоміжний метод: заповнити гріди
        // =========================
        private void Form1_Load(object sender, EventArgs e)
        {
            // Налаштовуємо DataGridView для X0
            dataGridViewX0.ColumnCount = 1;
            dataGridViewX0.RowCount = N;
            dataGridViewX0.Columns[0].HeaderText = "X0";
            for (int i = 0; i < N; i++)
                dataGridViewX0.Rows[i].HeaderCell.Value = "x" + (i + 1).ToString();

            // Налаштовуємо DataGridView для X*
            dataGridViewX.ColumnCount = 1;
            dataGridViewX.RowCount = N;
            dataGridViewX.Columns[0].HeaderText = "X*";
            for (int i = 0; i < N; i++)
                dataGridViewX.Rows[i].HeaderCell.Value = "x" + (i + 1).ToString();

            // Початкові значення з методички:
            // x1^0 = 0.75; x2^0 = 1.5; x3^0 = 4.0
            dataGridViewX0[0, 0].Value = "0.75";
            dataGridViewX0[0, 1].Value = "1.5";
            dataGridViewX0[0, 2].Value = "4.0";

            textBoxEps.Text = "0.000001";
            textBoxKMax.Text = "50";
        }

        // =========================
        // 5. Обробник кнопки "Розв'язати"
        // =========================
        private void buttonSolve_Click(object sender, EventArgs e)
        {
            try
            {
                double Eps = Convert.ToDouble(textBoxEps.Text);
                int KMax = Convert.ToInt32(textBoxKMax.Text);

                // читаємо початковий вектор X0 з гріда
                for (int i = 0; i < N; i++)
                {
                    object val = dataGridViewX0[0, i].Value;
                    X0[i + 1] = Convert.ToDouble(val);
                }

                // X = X0
                for (int i = 1; i <= N; i++)
                    X[i] = X0[i];

                double dxmax;
                int k;

                for (k = 1; k <= KMax; k++)
                {
                    // 1) Обчислюємо F(X)
                    FM(X, ref F);

                    // 2) Матриця Якобі в точці X
                    Jacob(X);

                    // 3) Розв'язуємо Ja * Dx = F (метод Гауса)
                    // У методичці рівняння Ja * Dx = F, а потім X_{k+1} = X_k - Dx
                    // тому передаємо F як праву частину
                    // ВАЖЛИВО: копіюємо F у локальний вектор b, щоб не зіпсувати F
                    double[] b = new double[4];
                    for (int i = 1; i <= N; i++)
                        b[i] = F[i];

                    // Копіюємо матрицю Ja в локальну, бо GAUSS її змінює
                    double[,] A = new double[4, 4];
                    for (int i = 1; i <= N; i++)
                        for (int j = 1; j <= N; j++)
                            A[i, j] = Ja[i, j];

                    GAUSS(A, b, ref Dx, N);

                    // 4) Нова ітерація X = X - Dx, та обчислення норми Dx
                    dxmax = 0.0;
                    for (int i = 1; i <= N; i++)
                    {
                        X[i] = X[i] - Dx[i];
                        if (Math.Abs(Dx[i]) > dxmax)
                            dxmax = Math.Abs(Dx[i]);
                    }

                    // 5) Перевірка збіжності
                    if (dxmax < Eps)
                    {
                        textBoxIter.Text = k.ToString();

                        // Вивід розв'язку у грід
                        for (int i = 0; i < N; i++)
                            dataGridViewX[0, i].Value = X[i + 1].ToString("0.000000");

                        MessageBox.Show("Розв'язок СНР знайдено.", "Метод Ньютона",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                // Якщо вийшли з циклу без return
                MessageBox.Show("За задану кількість ітерацій збіжності не досягнуто.",
                    "Метод Ньютона", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка введення даних:\n" + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
