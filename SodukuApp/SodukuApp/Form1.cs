using System.Drawing;

namespace SodukuApp
{
    public partial class Form1 : Form
    {
        private Button[,] gridButtons;
        private Label[,] notesLabels;
        private bool notes = false;
        private Soduku soduku = new Soduku();
        private int[] selcted = new int[2];
        private List<int[]> actions = new List<int[]>();
        const int cols = 9;
        const int rows = 9;
        const int gridWidth = 350;
        const int gridHeight = 350;
        const int tileWidth = gridWidth / cols;
        const int tileHeight = gridHeight / rows;
        const int gridTop = 23;
        const int gridLeft = 45;
        public Form1()
        {
            InitializeComponent();
        }
        //public void DrawLinePointF(PaintEventArgs e)
        //{

        //    Pen pen = new Pen(Color.Black, 2);
        //    for (int r = 0; r < rows; r++)
        //    {
        //        for (int c = 0; c < cols; c++)
        //        {
        //            e.Graphics.DrawLine(pen, gridLeft + (3 * tileWidth) * (r % 3), gridTop, gridLeft + (3 * tileWidth) * (r % 3), gridTop - (9 * tileWidth));
        //        }
        //    }

        //}

        private void CreateGrid(int rows, int cols, int tileWidth, int tileHeight, int gridTop, int gridLeft)
        {

            gridButtons = new Button[rows, cols];
            notesLabels = new Label[rows * 3, cols * 3];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {

                    gridButtons[r, c] = new Button()
                    {
                        Size = new Size(tileWidth, tileHeight),
                        Location = new Point(tileWidth * c + gridLeft, tileHeight * r + gridTop),
                        BackColor = Color.PapayaWhip,
                        Font = new Font("Arial", gridWidth / cols / 3), // font size proportional to width and # columns
                    };
                    if ((r / 3 == 1 && (c / 3 == 0 || c / 3 == 2)) || (c / 3 == 1 && (r / 3 == 0 || r / 3 == 2)))
                    {
                        gridButtons[r, c].BackColor = Color.Bisque;
                    }
                    gridButtons[r, c].ForeColor = Color.Black;

                    gridButtons[r, c].Click += new EventHandler(gridButtonClick);

                    Controls.Add(gridButtons[r, c]);
                }
            }

            //for (int r = 0; r < rows * 3; r++)
            //{
            //    for (int c = 0; c < cols * 3; c++)
            //    {

            //        notesLabels[r, c] = new Label()
            //        {


            //            Parent = gridButtons[r / 3, c / 3],
            //            BackColor = Color.Red,
            //            Size = new Size(tileWidth / 3 + 14, tileHeight / 3 + 14),
            //            Location = new Point((tileWidth / 3) * (c) + gridLeft + 2, (tileHeight / 3) * (r) + gridTop + 2),
            //            Font = new Font("Arial", gridWidth / (cols * 3) / 3), // font size proportional to width and # columns
            //        };



            //        Controls.Add(notesLabels[r, c]);
            //        notesLabels[r, c].BringToFront();
            //        notesLabels[r, c].Enabled = false;
            //        notesLabels[r, c].Hide();
            //        if (r % 2 != 0 && r % 3 != 0 && c % 2 != 0 && c % 3 != 0)
            //        {
            //            notesLabels[r, c].Text = "1";

            //        }
            //        //notesLabels[r, c].Parent = gridButtons[r / 3, c / 3];
            //        //notesLabels[r,c].BackColor = Color.Transparent;

            //    }
            //}

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            CreateGrid(rows, cols, tileWidth, tileHeight, gridTop, gridLeft);

            Start();
        }

        private void Start()
        {

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (soduku.getSoduku()[i, j] == "*")
                    {
                        gridButtons[i, j].Text = "";
                        gridButtons[i, j].Tag = "H";
                    }
                    else
                    {
                        gridButtons[i, j].Text = soduku.getSoduku()[i, j];
                        gridButtons[i, j].Tag = "G";
                    }
                }
            }
        }

        private void check()
        {
            int count;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (gridButtons[i, j].Text != "" && gridButtons[i, j].Text != soduku.getSoloution()[i, j])
                    {
                        gridButtons[i, j].ForeColor = Color.Red;
                    }
                    else
                    {
                        gridButtons[i, j].ForeColor = Color.Black;
                    }
                }
            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    
                    if (gridButtons[i, j].Text == gridButtons[selcted[0], selcted[1]].Text && gridButtons[i, j].Text != "")
                    {

                        gridButtons[i, j].BackColor = Color.PaleGoldenrod;

                    }


                }
            }
            for (int k = 0; k<10; k++)
            {
                count = 0;
                for(int i = 0; i<rows; i++)
                {
                    for(int j = 0; j<cols; j++)
                    {
                        if (gridButtons[i,j].Text == Convert.ToString(k))
                        {
                            count++;
                        }
                    }
                }
                if(count >= 9)
                {
                    switch (k)
                    {
                        case 1:
                            button1.Enabled = false;
                            break;

                        case 2:
                            button2.Enabled = false;
                            break;

                        case 3:
                            button3.Enabled = false;
                            break;

                        case 4:
                            button4.Enabled = false;
                            break;

                        case 5:
                             button5.Enabled = false;
                            break;

                        case 6:
                            button6.Enabled = false;
                            break;

                        case 7:
                            button7.Enabled = false;
                            break;

                        case 8:
                            button8.Enabled = false;
                            break;

                        case 9:
                            button9.Enabled = false;
                            break;


                    } 

                    

                }
            }
        }
        private void gridButtonClick(object sender, EventArgs e)
        {
            //if (((Button)sender).Text == "")
            //{  }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if ((i / 3 == 1 && (j / 3 == 0 || j / 3 == 2)) || (j / 3 == 1 && (i / 3 == 0 || i / 3 == 2)))
                    {
                        gridButtons[i, j].BackColor = Color.Bisque;
                    }
                    else
                    {
                        gridButtons[i, j].BackColor = Color.PapayaWhip;
                    }
                    
                }
            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (gridButtons[i, j] == (Button)sender)
                    {
                        selcted[0] = i;
                        selcted[1] = j;
                        gridButtons[i, j].BackColor = Color.PaleGoldenrod;
                        break;
                    }
                    

                }
            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (gridButtons[i, j].Text == gridButtons[selcted[0], selcted[1]].Text && gridButtons[i,j].Text !="")
                    {
                        
                        gridButtons[i, j].BackColor = Color.PaleGoldenrod;
                        
                    }


                }
            }
            //MessageBox.Show("Hallo");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UndoListAdd();
            if (gridButtons[selcted[0], selcted[1]].Tag != "G")
            {
                gridButtons[selcted[0], selcted[1]].Text = "1";
            }
            
            check();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UndoListAdd();
            if (gridButtons[selcted[0], selcted[1]].Tag != "G")
                gridButtons[selcted[0], selcted[1]].Text = "2";
            check();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            UndoListAdd();
            if (gridButtons[selcted[0], selcted[1]].Tag != "G")
                gridButtons[selcted[0], selcted[1]].Text = "9";
            check();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            UndoListAdd();
            if (gridButtons[selcted[0], selcted[1]].Tag != "G")
                gridButtons[selcted[0], selcted[1]].Text = "8";
            check();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            UndoListAdd();
            if (gridButtons[selcted[0], selcted[1]].Tag != "G")
                gridButtons[selcted[0], selcted[1]].Text = "6";
            check();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            UndoListAdd();
            if (gridButtons[selcted[0], selcted[1]].Tag != "G")
                gridButtons[selcted[0], selcted[1]].Text = "7";
            check();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            UndoListAdd();
            if (gridButtons[selcted[0], selcted[1]].Tag != "G")
                gridButtons[selcted[0], selcted[1]].Text = "3";
            check();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UndoListAdd();
            if (gridButtons[selcted[0], selcted[1]].Tag != "G")
                gridButtons[selcted[0], selcted[1]].Text = "4";
            check();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (notes == false)
            {
                UndoListAdd();
                if (gridButtons[selcted[0], selcted[1]].Tag != "G")
                    gridButtons[selcted[0], selcted[1]].Text = "5";
            }
            else
            {
                notesLabels[(selcted[0] * 3) + 1, (selcted[1] * 3) + 1].Text = "5";
            }
            check();


        }

        public void UndoListAdd()
        {
            int holder;
            if (gridButtons[selcted[0], selcted[1]].Text == "")
            {
                holder = 0;
            }
            else
            {
                holder = Convert.ToInt32(gridButtons[selcted[0], selcted[1]].Text);
            }

            int[] temp = { selcted[0], selcted[1], holder };
            actions.Add(temp);
        }

        private void UndoButton_Click(object sender, EventArgs e)
        {
            if (actions.Count > 0)
            {
                string holder;
                if (Convert.ToString(actions.Last()[2]) == "0")
                {
                    holder = "";
                }
                else
                {
                    holder = Convert.ToString(actions.Last()[2]);
                }
                gridButtons[actions.Last()[0], actions.Last()[1]].Text = holder;
                actions.Remove(actions.Last());
            }

        }

        private void NotesButton_CheckedChanged(object sender, EventArgs e)
        {
            if (notes == true)
                notes = false;
            else
                notes = true;


        }

        private void newGameButton_Click(object sender, EventArgs e)
        {
            soduku = new Soduku();
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button9.Enabled = true;
            Start();
        }
    }
}
