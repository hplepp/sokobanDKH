using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Sokoban
{
    public partial class FormGame : Form
    {
        // коды клеток
        private const int Floor = 0;
        private const int Wall = 1;
        private const int Target = 2;
        private const int Box = 3;
        private const int Player = 4;
        private const int BoxOnTarget = 5;
        private const int PlayerOnTarget = 6;

        // map[строка, столбец] = map[y, x]
        private int[,] map = new int[0, 0];
        private Image[] tiles = new Image[7];
        private int px;
        private int py;
        private int w;
        private int h;
        private int level;

        public FormGame()
        {
            InitializeComponent();

            dataGridViewField.ReadOnly = true;
            dataGridViewField.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridViewField.BackgroundColor = Color.White;

            KeyPreview = true;
            KeyDown += FormGame_KeyDown;
        }

        public FormGame(int level) : this()
        {
            LoadLevel(level);
        }

        // читает нужный уровень из levels.txt
        private void LoadLevel(int number)
        {
            level = number;

            string path = Path.Combine(Application.StartupPath, "levels.txt");

            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден: " + path);
                return;
            }

            string[] all = File.ReadAllLines(path);

            // делим файл на уровни по пустым строкам
            List<List<string>> levels = new List<List<string>>();
            List<string> lines = new List<string>();

            foreach (string line in all)
            {
                if (line.Trim().Length == 0)
                {
                    if (lines.Count > 0)
                    {
                        levels.Add(lines);
                        lines = new List<string>();
                    }
                    continue;
                }

                if (line.TrimStart().StartsWith(";")) continue;

                lines.Add(line);
            }
            if (lines.Count > 0) levels.Add(lines);

            if (number < 1 || number > levels.Count)
            {
                MessageBox.Show("Уровень " + number + " не найден");
                return;
            }

            lines = levels[number - 1];

            h = lines.Count;
            w = 0;
            foreach (string line in lines)
                if (line.Length > w) w = line.Length;

            map = new int[h, w];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    char c = x < lines[y].Length ? lines[y][x] : ' ';

                    if (c == '#') map[y, x] = Wall;
                    else if (c == '.') map[y, x] = Target;
                    else if (c == '$') map[y, x] = Box;
                    else if (c == '@')
                    {
                        map[y, x] = Player;
                        px = x;
                        py = y;
                    }
                    else map[y, x] = Floor;
                }
            }

            LoadTiles();
            BuildField();
            DrawField();

            Text = "Сокобан — уровень " + level;
        }

        // нарезает лист спрайтов sprites.png на плитки 50x50
        private void LoadTiles()
        {
            string path = Path.Combine(Application.StartupPath, "sprites.png");

            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден: " + path);
                return;
            }

            Bitmap sheet = new Bitmap(path);

            tiles[Floor] = Cut(sheet, 1, 1);
            tiles[Wall] = Cut(sheet, 0, 0);
            tiles[Box] = Cut(sheet, 1, 0);
            tiles[Target] = Cut(sheet, 2, 0);
            tiles[Player] = Cut(sheet, 0, 1);
            tiles[BoxOnTarget] = Cut(sheet, 2, 1);
            tiles[PlayerOnTarget] = tiles[Player];
        }

        private Image Cut(Bitmap sheet, int col, int row)
        {
            Rectangle rect = new Rectangle(col * 50, row * 50, 50, 50);
            return sheet.Clone(rect, sheet.PixelFormat);
        }

        // строит поле в DataGridView по размеру уровня
        private void BuildField()
        {
            dataGridViewField.Columns.Clear();
            dataGridViewField.Rows.Clear();

            for (int x = 0; x < w; x++)
            {
                DataGridViewImageColumn col = new DataGridViewImageColumn();
                col.Width = 50;
                col.ImageLayout = DataGridViewImageCellLayout.Zoom;
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridViewField.Columns.Add(col);
            }

            dataGridViewField.RowTemplate.Height = 50;
            dataGridViewField.Rows.Add(h);
            dataGridViewField.Size = new Size(w * 50, h * 50);
        }

        // ставит в клетки картинки по кодам
        private void DrawField()
        {
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    dataGridViewField[x, y].Value = tiles[map[y, x]];
                }
            }

            dataGridViewField.ClearSelection();
        }

        private void FormGame_KeyDown(object? sender, KeyEventArgs e)
        {
            int dx = 0;
            int dy = 0;

            if (e.KeyCode == Keys.Up) dy = -1;
            else if (e.KeyCode == Keys.Down) dy = 1;
            else if (e.KeyCode == Keys.Left) dx = -1;
            else if (e.KeyCode == Keys.Right) dx = 1;
            else return;

            e.Handled = true;
            TryMove(dx, dy);
        }

        // шаг игрока на клетку (dx, dy); ящик впереди толкается, если за ним свободно
        private void TryMove(int dx, int dy)
        {
            int nx = px + dx;
            int ny = py + dy;

            if (nx < 0 || ny < 0 || nx >= w || ny >= h) return;
            if (map[ny, nx] == Wall) return;

            // если впереди ящик — пробуем толкнуть
            if (map[ny, nx] == Box || map[ny, nx] == BoxOnTarget)
            {
                int bx = nx + dx;
                int by = ny + dy;

                if (bx < 0 || by < 0 || bx >= w || by >= h) return;
                if (map[by, bx] == Wall || map[by, bx] == Box || map[by, bx] == BoxOnTarget) return;

                map[by, bx] = (map[by, bx] == Target) ? BoxOnTarget : Box;
                map[ny, nx] = (map[ny, nx] == BoxOnTarget) ? Target : Floor;
            }

            map[ny, nx] = (map[ny, nx] == Target) ? PlayerOnTarget : Player;
            map[py, px] = (map[py, px] == PlayerOnTarget) ? Target : Floor;

            px = nx;
            py = ny;

            DrawField();
        }
    }
}
