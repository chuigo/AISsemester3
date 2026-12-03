    using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Shared;

namespace WinFormsApp
{
    public partial class CreateMinion : Form, IAddView
    {
        public event Action<MinionEventArgs> SaveClicked;
        public event Action<MinionEventArgs> InputChanged;
        private readonly ImageRender _imageRender;
        public CreateMinion(ImageRender imageRender)
        {
            _imageRender = imageRender;
            InitializeComponent();
            radioButtonOneEyes.Checked = true;
            CreateButton.Click += (s,e) => SaveClicked?.Invoke(new MinionEventArgs(textBoxName.Text.Trim(), (int)numericUpDownHeight.Value, !radioButtonOneEyes.Checked));
            textBoxName.TextChanged += (s, e) => InputChanged?.Invoke(new MinionEventArgs((int)numericUpDownHeight.Value, !radioButtonOneEyes.Checked));
            numericUpDownHeight.ValueChanged += (s, e) => InputChanged?.Invoke(new MinionEventArgs((int)numericUpDownHeight.Value, !radioButtonOneEyes.Checked));
            radionButtonTwoEyes.CheckedChanged += (s, e) => InputChanged?.Invoke(new MinionEventArgs((int)numericUpDownHeight.Value, !radioButtonOneEyes.Checked));
            radioButtonOneEyes.CheckedChanged += (s, e) => InputChanged?.Invoke(new MinionEventArgs((int)numericUpDownHeight.Value, !radioButtonOneEyes.Checked));
            this.Shown += (s, e) => InputChanged?.Invoke(new MinionEventArgs((int)numericUpDownHeight.Value, !radioButtonOneEyes.Checked));
        }

        public void RunView()
        {
            ShowDialog();
        }
        public void CloseView(string message)
        {
            MessageBox.Show(message);
            this.Close();
        }
        public void ShowError(string message)
        {
            MessageBox.Show(message);
        }
        public void ShowPreview(BodyType bodyType, bool twoEyes)
        {
            var old = pictureBoxBody.Image;
            pictureBoxBody.Image = _imageRender.Render(pictureBoxBody.Size, bodyType, twoEyes);
            old?.Dispose();
        }

        public MinionDTO GetMinionData()
        {
            return new MinionDTO
            {
                Name = textBoxName.Text,
                Height = (int)numericUpDownHeight.Value,
                HasTwoEyes = !radioButtonOneEyes.Checked
            };
        }
    }
}
