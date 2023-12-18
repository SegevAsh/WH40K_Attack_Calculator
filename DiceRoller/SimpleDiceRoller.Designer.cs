using System.Windows.Forms;

namespace DiceRoller
{
    partial class SimpleDiceRoller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.chosenNumBox = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.numDiceToRollBox = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.rollTheDiceButton = new System.Windows.Forms.Button();
            this.label25 = new System.Windows.Forms.Label();
            this.diceBelowBox = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.diceAboveOrEqualBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.chosenNumBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiceToRollBox)).BeginInit();
            this.SuspendLayout();
            // 
            // chosenNumBox
            // 
            this.chosenNumBox.Location = new System.Drawing.Point(12, 85);
            this.chosenNumBox.Name = "chosenNumBox";
            this.chosenNumBox.Size = new System.Drawing.Size(131, 27);
            this.chosenNumBox.TabIndex = 10;
            this.chosenNumBox.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Chosen number";
            // 
            // numDiceToRollBox
            // 
            this.numDiceToRollBox.Location = new System.Drawing.Point(12, 32);
            this.numDiceToRollBox.Name = "numDiceToRollBox";
            this.numDiceToRollBox.Size = new System.Drawing.Size(131, 27);
            this.numDiceToRollBox.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "Dice to roll";
            // 
            // rollTheDiceButton
            // 
            this.rollTheDiceButton.Location = new System.Drawing.Point(149, 12);
            this.rollTheDiceButton.Name = "rollTheDiceButton";
            this.rollTheDiceButton.Size = new System.Drawing.Size(109, 29);
            this.rollTheDiceButton.TabIndex = 44;
            this.rollTheDiceButton.Text = "Roll the dice!";
            this.rollTheDiceButton.UseVisualStyleBackColor = true;
            // 
            // label25
            // 
            this.label25.Location = new System.Drawing.Point(191, 77);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(127, 22);
            this.label25.TabIndex = 51;
            this.label25.Text = "Dice below";
            // 
            // diceBelowBox
            // 
            this.diceBelowBox.Location = new System.Drawing.Point(152, 74);
            this.diceBelowBox.Name = "diceBelowBox";
            this.diceBelowBox.Size = new System.Drawing.Size(33, 27);
            this.diceBelowBox.TabIndex = 50;
            this.diceBelowBox.Text = "0";
            // 
            // label24
            // 
            this.label24.Location = new System.Drawing.Point(191, 44);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(146, 24);
            this.label24.TabIndex = 49;
            this.label24.Text = "Dice above or equal";
            // 
            // diceAboveOrEqualBox
            // 
            this.diceAboveOrEqualBox.Location = new System.Drawing.Point(152, 41);
            this.diceAboveOrEqualBox.Name = "diceAboveOrEqualBox";
            this.diceAboveOrEqualBox.Size = new System.Drawing.Size(33, 27);
            this.diceAboveOrEqualBox.TabIndex = 48;
            this.diceAboveOrEqualBox.Text = "0";
            // 
            // SimpleDiceRoller
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(344, 125);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.diceBelowBox);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.diceAboveOrEqualBox);
            this.Controls.Add(this.rollTheDiceButton);
            this.Controls.Add(this.chosenNumBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numDiceToRollBox);
            this.Controls.Add(this.label1);
            this.Name = "SimpleDiceRoller";
            this.Text = "SimpleDiceRoller";
            ((System.ComponentModel.ISupportInitialize)(this.chosenNumBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiceToRollBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private NumericUpDown chosenNumBox;
        private Label label2;
        private NumericUpDown numDiceToRollBox;
        private Label label1;
        private Button rollTheDiceButton;
        private Label label25;
        private TextBox diceBelowBox;
        private Label label24;
        private TextBox diceAboveOrEqualBox;
    }
}