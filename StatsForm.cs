using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class StatsForm : Form
    {
        public StatsForm(string playerName, string playerClass, int hp, int xp, double atk, bool alive, List<string> log)
        {
                InitializeComponent();

                // This is the list to show who you are and what class, how much health, how much xp, and the attack damage, and if you are alive or not
                lblSummary.Text =
                "Name: " + playerName + "\n" +
                "Class: " + playerClass + "\n" +
                "Hp: " + hp + "\n" +
                "XP: " + xp + "\n" +
                "Attack: " + atk + "\n" +
                "Status: " + (alive ? "Alive" : "Defeated");

            // This is the list showing what i did like save, attack, load and  others
                  lstBattleLogCopy.Items.Clear();
                 for (int i = 0; i < log.Count; i++)
                 {

                  lstBattleLogCopy.Items.Add(log[i]);

                 }
        }
        // This is just closing this form. NOT the whole thing
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
