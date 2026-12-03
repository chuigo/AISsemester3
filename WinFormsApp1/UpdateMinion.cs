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
    public partial class UpdateMinion : Form, IUpdateView
    {
        private readonly ImageRender _imageRender;
        public event Action<MinionEventArgs> SaveClicked;
        public event Action<MinionEventArgs> InputChanged;
        public UpdateMinion(ImageRender imageRender)
        {
            InitializeComponent();
            _imageRender = imageRender;
            UpdateButton.Click += (s, e) => SaveClicked?.Invoke(new MinionEventArgs(textBoxName.Text.Trim(), (int)numericUpDownHeight.Value, !radioButtonOneEye.Checked));
            textBoxName.TextChanged += (s, e) => InputChanged?.Invoke(new MinionEventArgs((int)numericUpDownHeight.Value, !radioButtonOneEye.Checked));
            numericUpDownHeight.ValueChanged += (s, e) => InputChanged?.Invoke(new MinionEventArgs((int)numericUpDownHeight.Value, !radioButtonOneEye.Checked));
            radioButtonTwoEyes.CheckedChanged += (s, e) => InputChanged?.Invoke(new MinionEventArgs((int)numericUpDownHeight.Value, !radioButtonOneEye.Checked));
            radioButtonOneEye.CheckedChanged += (s, e) => InputChanged?.Invoke(new MinionEventArgs((int)numericUpDownHeight.Value, !radioButtonOneEye.Checked));
            this.Shown += (s, e) => InputChanged?.Invoke(new MinionEventArgs((int)numericUpDownHeight.Value, !radioButtonOneEye.Checked));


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

        public void SetMinion(MinionDTO minion)
        {
            textBoxName.Text = minion.Name;
            numericUpDownHeight.Value = minion.Height;
            if (minion.HasTwoEyes)
            {
                radioButtonTwoEyes.Checked = true;
            }
            else
            {
                radioButtonOneEye.Checked = true;
            }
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
    }
}

