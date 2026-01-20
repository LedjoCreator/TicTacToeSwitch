using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicTacToeSwitch
{
	public partial class Form1 : Form
	{

		bool isXTurn = true;
		int scoreX = 0;
		int scoreO = 0;
		int moveCount = 0;
		public Form1()
		{
			InitializeComponent();
			AddClickEvents();
			UpdateScore();
		}

		void AddClickEvents()
		{
			foreach(Control c in Controls)
			{
				if (c is Button btn && btn != btnReset)
				{
					btn.Click += Button_Click;
				}
			}
		}
		private void Button_Click(object sender ,EventArgs e)
		{
			Button btn = (Button)sender;
			if (btn.Text != "")
				return;
			btn.Text = isXTurn ? "X" : "O";
			btn.ForeColor = isXTurn ? Color.Blue : Color.Red;
			moveCount++;


			if(CheckWinner())
			{
				if (isXTurn) scoreX++; else  scoreO++;
				MessageBox.Show($"{btn.Text} FITON");
				UpdateScore();
				ResetBoard();
				return;
			}

			if( moveCount == 9)
			{
				MessageBox.Show("Barazim");
				ResetBoard();
				return;
			}
			isXTurn  = !isXTurn;
		}

		bool CheckWinner()
		{
			string[,] b =
			{
				{ btn1.Text, btn2.Text, btn3.Text },
				{ btn4.Text, btn5.Text, btn6.Text },
				{ btn7.Text, btn8.Text, btn9.Text}
			};
			for(int i = 0; i < 3; i++)
			{
				if (b[i, 0] != "" && b[i, 0] == b[i, 1] && b[i, 1] == b[i, 2]) return true;
				if (b[0, i] != "" && b[0, i] == b[1, i] && b[1, i] == b[2, i]) return true;
		
			}
			if (b[0, 0] != "" && b[0, 0] == b[1, 1] && b[1, 1] == b[2, 2])
				return true;
			if (b[0, 2] != "" && b[0, 2] == b[1, 1] && b[1, 1] == b[2, 0])
				return true;

			return false;
		}
		private void Form1_Load(object sender, EventArgs e)
		{

		}

		void ResetBoard()
		{
			
			foreach(Control c in Controls)
			{
				if (c is Button btn && btn != btnReset)
				{
			       btn.Text="";

				}
				isXTurn = true;
				moveCount = 0;
             }
		}
		void UpdateScore()
		{
			lblScoreX.Text=$"X:{scoreX.ToString()}";
			lblScoreO.Text = $"O:{scoreO.ToString()}";
		}

		private void btnReset_Click(object sender, EventArgs e)
		{
			scoreO = scoreX = 0;
			UpdateScore();
			ResetBoard();
		}
	}
}
