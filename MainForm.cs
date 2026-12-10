using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class MainForm : Form
    {
        
        private string playerName = ""; // Stores player's name
        private string playerClass = ""; // Stores chosen class
        private int health = 0; // Stores health points
        private int xp = 0; // Stores experience points
        private double attackPower = 0; // Stores attack strength
        private bool isAlive = false; // Tacks if player is alive

        // List to store battle messges
        private List<string> battleLog = new List<string>();

        // Random object for damage calculation
        private readonly Random rng = new Random();


        public MainForm()
        {
            InitializeComponent();

            // Add class options to ComboBox
            cmbClass.Items.AddRange(new object[] { "Warrior", "Mage" });
            cmbClass.SelectedIndex = 0;

            // Disable game buttons until character is created
            SetGameButtons(false);

            lblStatus.Text = "Enter name, pick class, click Create.";
            UpdateUI();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Decision Logic: stop if name is empty
            if (string.IsNullOrWhiteSpace(txtPlayerName.Text))
            {
                lblStatus.Text = "Type a player name first";
                return;
            }

            // Call function to create player
            CreateCharacter(txtPlayerName.Text, cmbClass.SelectedItem.ToString());

            // Enable gameplay buttons
            SetGameButtons(true);

            lblStatus.Text = "Character created!";

            UpdateUI();
        }

        private void btnFight_Click(object sender, EventArgs e)
        {
            // Decesion Logic: stop if player is dead
            if (!isAlive)
            {

                lblStatus.Text = "You are defeated. Load or Create again.";
                SetGameButtons(false);
                return;
            }

            // Call fight function (contains loop)
            FightEnemy();
            UpdateUI();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveCharacter("character.txt");
                lblStatus.Text = "Saved character.";
            }
            catch (Exception ex) 
            { 
            
                // Exception handling
                lblStatus.Text = "Save failed: " + ex.Message;
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                LoadCharacter("character.txt");
                lblStatus.Text = "Loaded character.";


                SetGameButtons(isAlive);
                UpdateUI();
            }
            catch (Exception ex)
            {
                // Exception handling
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }

        private void btnOpenStats_Click(object sender, EventArgs e)
        {
            // Open second form and send character data
            StatsForm stats = new StatsForm(playerName, playerClass, health, xp, attackPower, isAlive, battleLog);
            stats.ShowDialog();
        }

        private void CreateCharacter(string name, string chosenClass)
        {
            playerName = name;
            playerClass = chosenClass;

            xp = 0;
            isAlive = true;

            // Decision Logic: class affects stats
            if (chosenClass == "Warrior")
            {
                health = 120;
                attackPower = 12;
            }
            else
            {
                health = 90;
                attackPower = 16;
            }
            battleLog.Clear();
            battleLog.Add($"Created {playerClass} named {playerName}.");
        }

        private void FightEnemy()
        {
            int enemyHealth = chkHardMode.Checked ? 80 : 60;
            battleLog.Add("Enemy appears!");

            // loop until one side reaches 0 hp
            while(enemyHealth > 0 && health > 0)
            {
                int hit = CalculateDamage();
                enemyHealth -= hit;
                battleLog.Add($"You hit {hit}. Enemy HP: {Math.Max(enemyHealth, 0)}");

                if (enemyHealth <= 0) break;

                int enemyHit = rng.Next(5, 13);
                health -= enemyHit;
                battleLog.Add($"Enemy hits {enemyHit}. Your HP: {Math.Max(health, 0)}");
            }

            // Determine outcome
            if ( health <= 0)
            {
                health = 0;
                isAlive = false;
                battleLog.Add("You were defeated.");
                lblStatus.Text = "Defeated!";
                SetGameButtons(false);
            }
            else 
            {
                xp += 10;
                battleLog.Add("You won! +10 XP.");
                lblStatus.Text = "Victory! + 10 XP.";
            }
        }

        private void UpdateUI()
        {
            // This updates the health and xp and it will contiune this loop
            lblHealth.Text = "HP: " + health;
            lblXp.Text = "XP: " + xp;

            lstBattleLog.Items.Clear();
            for (int i = 0; i < battleLog.Count; i++)
                lstBattleLog.Items.Add(battleLog[i]);
        }

        private void SaveCharacter(string filename)
        {
            // This is when i click save it will tell me where its save to find character.txt
            string path = Path.Combine(Application.StartupPath, filename);

            File.WriteAllLines(path, new string[]
            {
                playerName,
                playerClass,
                health.ToString(),
                xp.ToString(),
                attackPower.ToString(),
                isAlive.ToString()
            });

            MessageBox.Show("Saved to: " + path);
        }

        private void LoadCharacter(string filename)
        {
            
            string path = Path.Combine(Application.StartupPath, filename);

            // This is where its telling me if the file does not exist the message will show.
            if (!File.Exists(path))
                throw new FileNotFoundException("Save file not found");

            string[] lines = File.ReadAllLines(path);

            if (lines.Length < 6)
                throw new FormatException("Save file is missing data.");

            playerName = lines[0];
            playerClass = lines[1];
            health = int.Parse(lines[2]);
            xp = int.Parse(lines[3]);
            attackPower = double.Parse(lines[4]);
            isAlive = bool.Parse(lines[5]);

            txtPlayerName.Text = playerName;
            cmbClass.SelectedItem = playerClass;
            
            //This shows that the file was found.

            battleLog.Add("Loaded character from file.");
        }

        private void SetGameButtons(bool enabled)
        {
            btnFight.Enabled = enabled;
            btnHeal.Enabled = enabled;
            btnSave.Enabled = enabled;
            btnOpenStats.Enabled = enabled;


            btnLoad.Enabled = true;
        }
        private int CalculateDamage()
        {
            // Damage = attack power + random bonus
            return (int)attackPower + rng.Next(0, 6);
        }

        private void btnHeal_Click(object sender, EventArgs e)
        {
            // If I die I can't heal my self.
            if (!isAlive)
            {
                lblStatus.Text = "You cannot heal when defeated.";
                    return;
            }
            // However I can heal when I am alive.
            health += 10;
            battleLog.Add("Healed +10 HP");
            lblStatus.Text = "Healed +10 HP.";
            UpdateUI();
        }
    }
}
