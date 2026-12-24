namespace Sokoban
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
            comboBoxLevelSelect.SelectedIndex = 0;
        }

        private void comboBoxLevelSelect_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonPlay_Click(object? sender, EventArgs e)
        {
            int level = comboBoxLevelSelect.SelectedIndex + 1;
            FormGame game = new FormGame(level);
            game.Show();
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {

        }
    }
}
