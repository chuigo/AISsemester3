using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using Shared;

namespace WinFormsApp
{
    public partial class MainForm : Form , IView
    {    
        public event Action AddMinionRequested;
        public event Action<GroupingEventArgs> GroupingSelected;
        public event Action StartGameClicked;
        public event Action GetMinions;
        public event Action DeleteMinionClicked;
        public event Action UpdateMinionClicked;
        public event Action<MinionEventArgs> MinionSendClicked;
        public event Action<string> SearchTextChanged;
        private readonly ImageRender imageRender;
        public MainForm(ImageRender imageRender)
        {
            InitializeComponent();
            InitializeListViewMinions();
            this.imageRender = imageRender;
            buttonStart.Click += ButtonStartClicked;
            ButtonCreate.Click += (s, e) => AddMinionRequested();
            ButtonUpdate.Click += (s, e) => UpdateMinionClicked();
            ButtonDelete.Click += (s, e) => DeleteMinionClicked();
            textBoxName.TextChanged += (s,e) => SearchTextChanged?.Invoke(textBoxName.Text);
            buttonSend.Click += (s, e) =>
            {
                if (listViewMinions.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Сначала выберите миньона в списке.", "Отправка");
                    return;
                }

                int id = (int)listViewMinions.SelectedItems[0].Tag;
                MinionSendClicked?.Invoke(new MinionEventArgs(id));
            };
            radioButtonHigh.CheckedChanged += CheckedChangedGrouping;
            radioButtonMedium.CheckedChanged += CheckedChangedGrouping;
            radioButtonShort.CheckedChanged += CheckedChangedGrouping;
            radioButtonReset.CheckedChanged += CheckedChangedGrouping;
            radioButtonReset.Checked = true;
            GruText.Text = "Привет! Можешь помочь с учетом всех моих миньонов?\nА то я уже со счету сбился, их так много!" +
                "\nЕсли готов, нажми кнопку <НАЧАТЬ>";
            ButtonCreate.Visible = false;
            ButtonUpdate.Visible = false;
            ButtonDelete.Visible = false;
            buttonSend.Visible = false;
        }
        /// <summary>
        /// Перерисовывает отображение при нажатии на кнопку старта
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonStartClicked(object sender, EventArgs e)
        {
            StartGameClicked?.Invoke();
            buttonStart.Visible = false;
            ButtonCreate.Visible = true;
            ButtonUpdate.Visible = true;
            ButtonDelete.Visible = true;
        }

        /// <summary>
        /// Испускает событие изменения группировки в зависимости от выбранной кнопки
        /// </summary>
        /// <param name="sender">выбранная кнопка</param>
        /// <param name="e">eventargs</param>
        private void CheckedChangedGrouping(object sender, EventArgs e)
        {
            if (sender == radioButtonShort && radioButtonShort.Checked)
            {
                GroupingSelected?.Invoke(new GroupingEventArgs(1));
            }
            else if (sender == radioButtonMedium && radioButtonMedium.Checked)
            {
                GroupingSelected?.Invoke(new GroupingEventArgs(2));
            }
            else if (sender == radioButtonHigh && radioButtonHigh.Checked)
            {
                GroupingSelected?.Invoke(new GroupingEventArgs(3));
            }
            else if (sender == radioButtonReset && radioButtonReset.Checked)
            {
                GroupingSelected?.Invoke(new GroupingEventArgs(0));
            }
        }

        /// <summary>
        /// Создает отображение списка на форме
        /// </summary>
        private void InitializeListViewMinions()
        {
            listViewMinions.MultiSelect = false;
            listViewMinions.View = View.Details;
            listViewMinions.FullRowSelect = true;
            listViewMinions.GridLines = true;
            listViewMinions.Columns.Clear();
            listViewMinions.Columns.Add("ID", 60);
            listViewMinions.Columns.Add("Имя", 90);
            listViewMinions.Columns.Add("Рост", 60);
            listViewMinions.Columns.Add("Количество глаз", 150);
        }

        public void ShowMinions(List<MinionDTO> minions, bool canSend = false)
        {
            listViewMinions.Items.Clear();
            foreach (var minion in minions)
            {
                var item = new ListViewItem(minion.ID.ToString())
                {
                    Tag = minion.ID
                };
                item.SubItems.Add(minion.Name);
                item.SubItems.Add(minion.Height.ToString());
                int eyes = minion.HasTwoEyes ? 2 : 1;
                item.SubItems.Add(eyes.ToString());
                listViewMinions.Items.Add(item);
            }
            buttonSend.Visible = canSend;
        }
        public void ShowError(string message)
        {
            MessageBox.Show(message);
        }
        public void RefreshView(string gruText, List<MinionDTO> minions)
        {
            GruText.Text = gruText;
            ShowMinions(minions);
        }

        public void RenderSearchResults(List<MinionDTO> minions, string result)
        {
            ShowMinions(minions);
        }
        public void RequestMinionToSend()
        {
            buttonSend.Visible = true;
            int id = (int)listViewMinions.SelectedItems[0].Tag;
            MinionSendClicked?.Invoke(new MinionEventArgs(id));
            buttonSend.Visible = false;
        }
        public int? RequestMinionId()
        {
            if (listViewMinions.SelectedItems.Count == 0)
            {
                return null;
            }
            return (int)listViewMinions.SelectedItems[0].Tag;
        }

        public IAddView ShowAddView()
        {
            IAddView view = new CreateMinion(imageRender);
            return view;
        }

        public IUpdateView ShowUpdateView()
        {
            IUpdateView view = new UpdateMinion(imageRender);
            return view;
        }
    }
}
