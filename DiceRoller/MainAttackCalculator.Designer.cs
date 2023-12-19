using System.Windows.Forms;

namespace DiceRoller
{
    partial class MainAttackCalculator
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.numAttacksBox = new System.Windows.Forms.NumericUpDown();
            this.strengthBox = new System.Windows.Forms.NumericUpDown();
            this.ballisticsWeaponsSkillBox = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.apBox = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.damageBox = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.hitModifierBox = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.criticalHitBox = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.criticalHitEffectDropdown = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.hitRerollModeDropdown = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.woundRerollModeDropdown = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.criticalWoundEffectDropdown = new System.Windows.Forms.ComboBox();
            this.criticalWoundBox = new System.Windows.Forms.NumericUpDown();
            this.label15 = new System.Windows.Forms.Label();
            this.woundModifierBox = new System.Windows.Forms.NumericUpDown();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.saveBox = new System.Windows.Forms.NumericUpDown();
            this.label18 = new System.Windows.Forms.Label();
            this.toughnessBox = new System.Windows.Forms.NumericUpDown();
            this.label19 = new System.Windows.Forms.Label();
            this.modelWoundsBox = new System.Windows.Forms.NumericUpDown();
            this.label20 = new System.Windows.Forms.Label();
            this.saveModifierBox = new System.Windows.Forms.NumericUpDown();
            this.label21 = new System.Windows.Forms.Label();
            this.invulnSaveBox = new System.Windows.Forms.NumericUpDown();
            this.label22 = new System.Windows.Forms.Label();
            this.inCoverTickBox = new System.Windows.Forms.CheckBox();
            this.label23 = new System.Windows.Forms.Label();
            this.saveRerollModeDropdown = new System.Windows.Forms.ComboBox();
            this.rollTheDiceButton = new System.Windows.Forms.Button();
            this.label26 = new System.Windows.Forms.Label();
            this.failedWoundsBox = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.successfulWoundsBox = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.remainingDamageBox = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.modelsKilledBox = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.failedSavesBox = new System.Windows.Forms.TextBox();
            this.label31 = new System.Windows.Forms.Label();
            this.successfulSavesBox = new System.Windows.Forms.TextBox();
            this.openLoginButton = new System.Windows.Forms.Button();
            this.openDiceRollerButton = new System.Windows.Forms.Button();
            this.successfulHitsBox = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.failedHitsBox = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.feelNoPainBox = new System.Windows.Forms.NumericUpDown();
            this.label32 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numAttacksBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.strengthBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ballisticsWeaponsSkillBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.apBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.damageBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitModifierBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.criticalHitBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.criticalWoundBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.woundModifierBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saveBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.toughnessBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.modelWoundsBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saveModifierBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.invulnSaveBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.feelNoPainBox)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(-1, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "General attacker stats";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 18);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Number of attacks";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(108, 18);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Strength";
            // 
            // numAttacksBox
            // 
            this.numAttacksBox.Location = new System.Drawing.Point(5, 33);
            this.numAttacksBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numAttacksBox.Name = "numAttacksBox";
            this.numAttacksBox.Size = new System.Drawing.Size(98, 20);
            this.numAttacksBox.TabIndex = 3;
            // 
            // strengthBox
            // 
            this.strengthBox.Location = new System.Drawing.Point(108, 33);
            this.strengthBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.strengthBox.Name = "strengthBox";
            this.strengthBox.Size = new System.Drawing.Size(98, 20);
            this.strengthBox.TabIndex = 4;
            this.strengthBox.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // ballisticsWeaponsSkillBox
            // 
            this.ballisticsWeaponsSkillBox.Location = new System.Drawing.Point(5, 67);
            this.ballisticsWeaponsSkillBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ballisticsWeaponsSkillBox.Name = "ballisticsWeaponsSkillBox";
            this.ballisticsWeaponsSkillBox.Size = new System.Drawing.Size(98, 20);
            this.ballisticsWeaponsSkillBox.TabIndex = 6;
            this.ballisticsWeaponsSkillBox.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 53);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "BS/WS";
            // 
            // apBox
            // 
            this.apBox.Location = new System.Drawing.Point(108, 67);
            this.apBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.apBox.Name = "apBox";
            this.apBox.Size = new System.Drawing.Size(98, 20);
            this.apBox.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(108, 53);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(21, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "AP";
            // 
            // damageBox
            // 
            this.damageBox.Location = new System.Drawing.Point(211, 67);
            this.damageBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.damageBox.Name = "damageBox";
            this.damageBox.Size = new System.Drawing.Size(98, 20);
            this.damageBox.TabIndex = 10;
            this.damageBox.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(211, 53);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Damage";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(-1, 87);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 20);
            this.label7.TabIndex = 11;
            this.label7.Text = "Hit roll stats";
            // 
            // hitModifierBox
            // 
            this.hitModifierBox.Location = new System.Drawing.Point(5, 119);
            this.hitModifierBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.hitModifierBox.Name = "hitModifierBox";
            this.hitModifierBox.Size = new System.Drawing.Size(98, 20);
            this.hitModifierBox.TabIndex = 13;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(5, 103);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 13);
            this.label8.TabIndex = 12;
            this.label8.Text = "Hit roll modifier";
            // 
            // criticalHitBox
            // 
            this.criticalHitBox.Location = new System.Drawing.Point(5, 153);
            this.criticalHitBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.criticalHitBox.Name = "criticalHitBox";
            this.criticalHitBox.Size = new System.Drawing.Size(98, 20);
            this.criticalHitBox.TabIndex = 15;
            this.criticalHitBox.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(5, 138);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(136, 13);
            this.label9.TabIndex = 14;
            this.label9.Text = "Minimum value of crit hit roll";
            // 
            // criticalHitEffectDropdown
            // 
            this.criticalHitEffectDropdown.FormattingEnabled = true;
            this.criticalHitEffectDropdown.Items.AddRange(new object[] {
            "Hit explodes",
            "Additional mortal wound"});
            this.criticalHitEffectDropdown.Location = new System.Drawing.Point(176, 119);
            this.criticalHitEffectDropdown.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.criticalHitEffectDropdown.Name = "criticalHitEffectDropdown";
            this.criticalHitEffectDropdown.Size = new System.Drawing.Size(164, 21);
            this.criticalHitEffectDropdown.TabIndex = 16;
            this.criticalHitEffectDropdown.Text = "Hit explodes";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(176, 103);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(82, 13);
            this.label10.TabIndex = 17;
            this.label10.Text = "Crit hit roll effect";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(176, 138);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(91, 13);
            this.label11.TabIndex = 19;
            this.label11.Text = "Hit reroll condition";
            // 
            // hitRerollModeDropdown
            // 
            this.hitRerollModeDropdown.FormattingEnabled = true;
            this.hitRerollModeDropdown.Items.AddRange(new object[] {
            "No rerolls",
            "Hit rolls of 1",
            "Failed hit rolls"});
            this.hitRerollModeDropdown.Location = new System.Drawing.Point(176, 154);
            this.hitRerollModeDropdown.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.hitRerollModeDropdown.Name = "hitRerollModeDropdown";
            this.hitRerollModeDropdown.Size = new System.Drawing.Size(164, 21);
            this.hitRerollModeDropdown.TabIndex = 18;
            this.hitRerollModeDropdown.Text = "No rerolls";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label12.Location = new System.Drawing.Point(-1, 172);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(139, 20);
            this.label12.TabIndex = 20;
            this.label12.Text = "Wound roll stats";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(176, 226);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(113, 13);
            this.label13.TabIndex = 28;
            this.label13.Text = "Wound reroll condition";
            // 
            // woundRerollModeDropdown
            // 
            this.woundRerollModeDropdown.FormattingEnabled = true;
            this.woundRerollModeDropdown.Items.AddRange(new object[] {
            "No rerolls",
            "Wound rolls of 1",
            "Failed wound rolls"});
            this.woundRerollModeDropdown.Location = new System.Drawing.Point(176, 240);
            this.woundRerollModeDropdown.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.woundRerollModeDropdown.Name = "woundRerollModeDropdown";
            this.woundRerollModeDropdown.Size = new System.Drawing.Size(164, 21);
            this.woundRerollModeDropdown.TabIndex = 27;
            this.woundRerollModeDropdown.Text = "No rerolls";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(176, 191);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(103, 13);
            this.label14.TabIndex = 26;
            this.label14.Text = "Crit wound roll effect";
            // 
            // criticalWoundEffectDropdown
            // 
            this.criticalWoundEffectDropdown.FormattingEnabled = true;
            this.criticalWoundEffectDropdown.Items.AddRange(new object[] {
            "Additional mortal wound"});
            this.criticalWoundEffectDropdown.Location = new System.Drawing.Point(176, 206);
            this.criticalWoundEffectDropdown.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.criticalWoundEffectDropdown.Name = "criticalWoundEffectDropdown";
            this.criticalWoundEffectDropdown.Size = new System.Drawing.Size(164, 21);
            this.criticalWoundEffectDropdown.TabIndex = 25;
            this.criticalWoundEffectDropdown.Text = "Additional mortal wound";
            // 
            // criticalWoundBox
            // 
            this.criticalWoundBox.Location = new System.Drawing.Point(5, 240);
            this.criticalWoundBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.criticalWoundBox.Name = "criticalWoundBox";
            this.criticalWoundBox.Size = new System.Drawing.Size(98, 20);
            this.criticalWoundBox.TabIndex = 24;
            this.criticalWoundBox.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(5, 225);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(157, 13);
            this.label15.TabIndex = 23;
            this.label15.Text = "Minimum value of crit wound roll";
            // 
            // woundModifierBox
            // 
            this.woundModifierBox.Location = new System.Drawing.Point(5, 206);
            this.woundModifierBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.woundModifierBox.Name = "woundModifierBox";
            this.woundModifierBox.Size = new System.Drawing.Size(98, 20);
            this.woundModifierBox.TabIndex = 22;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(5, 191);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(97, 13);
            this.label16.TabIndex = 21;
            this.label16.Text = "Wound roll modifier";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label17.Location = new System.Drawing.Point(-1, 259);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(143, 20);
            this.label17.TabIndex = 29;
            this.label17.Text = "Enemy unit stats";
            // 
            // saveBox
            // 
            this.saveBox.Location = new System.Drawing.Point(5, 329);
            this.saveBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.saveBox.Name = "saveBox";
            this.saveBox.Size = new System.Drawing.Size(98, 20);
            this.saveBox.TabIndex = 33;
            this.saveBox.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(5, 314);
            this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(32, 13);
            this.label18.TabIndex = 32;
            this.label18.Text = "Save";
            // 
            // toughnessBox
            // 
            this.toughnessBox.Location = new System.Drawing.Point(5, 295);
            this.toughnessBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.toughnessBox.Name = "toughnessBox";
            this.toughnessBox.Size = new System.Drawing.Size(98, 20);
            this.toughnessBox.TabIndex = 31;
            this.toughnessBox.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(5, 280);
            this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(60, 13);
            this.label19.TabIndex = 30;
            this.label19.Text = "Toughness";
            // 
            // modelWoundsBox
            // 
            this.modelWoundsBox.Location = new System.Drawing.Point(208, 329);
            this.modelWoundsBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.modelWoundsBox.Name = "modelWoundsBox";
            this.modelWoundsBox.Size = new System.Drawing.Size(98, 20);
            this.modelWoundsBox.TabIndex = 37;
            this.modelWoundsBox.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(208, 314);
            this.label20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(96, 13);
            this.label20.TabIndex = 36;
            this.label20.Text = "Wounds per model";
            // 
            // saveModifierBox
            // 
            this.saveModifierBox.Location = new System.Drawing.Point(108, 295);
            this.saveModifierBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.saveModifierBox.Name = "saveModifierBox";
            this.saveModifierBox.Size = new System.Drawing.Size(98, 20);
            this.saveModifierBox.TabIndex = 35;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(108, 280);
            this.label21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(87, 13);
            this.label21.TabIndex = 34;
            this.label21.Text = "Save roll modifier";
            // 
            // invulnSaveBox
            // 
            this.invulnSaveBox.Location = new System.Drawing.Point(208, 295);
            this.invulnSaveBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.invulnSaveBox.Name = "invulnSaveBox";
            this.invulnSaveBox.Size = new System.Drawing.Size(98, 20);
            this.invulnSaveBox.TabIndex = 39;
            this.invulnSaveBox.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(208, 280);
            this.label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(91, 13);
            this.label22.TabIndex = 38;
            this.label22.Text = "Invulnerable save";
            // 
            // inCoverTickBox
            // 
            this.inCoverTickBox.AutoSize = true;
            this.inCoverTickBox.Location = new System.Drawing.Point(103, 329);
            this.inCoverTickBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.inCoverTickBox.Name = "inCoverTickBox";
            this.inCoverTickBox.Size = new System.Drawing.Size(105, 17);
            this.inCoverTickBox.TabIndex = 40;
            this.inCoverTickBox.Text = "Enemy in cover?";
            this.inCoverTickBox.UseVisualStyleBackColor = true;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(5, 349);
            this.label23.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(103, 13);
            this.label23.TabIndex = 42;
            this.label23.Text = "Save reroll condition";
            // 
            // saveRerollModeDropdown
            // 
            this.saveRerollModeDropdown.FormattingEnabled = true;
            this.saveRerollModeDropdown.Items.AddRange(new object[] {
            "No rerolls",
            "Save rolls of 1",
            "Failed save rolls"});
            this.saveRerollModeDropdown.Location = new System.Drawing.Point(5, 364);
            this.saveRerollModeDropdown.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.saveRerollModeDropdown.Name = "saveRerollModeDropdown";
            this.saveRerollModeDropdown.Size = new System.Drawing.Size(164, 21);
            this.saveRerollModeDropdown.TabIndex = 41;
            this.saveRerollModeDropdown.Text = "No rerolls";
            // 
            // rollTheDiceButton
            // 
            this.rollTheDiceButton.Location = new System.Drawing.Point(141, 386);
            this.rollTheDiceButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rollTheDiceButton.Name = "rollTheDiceButton";
            this.rollTheDiceButton.Size = new System.Drawing.Size(82, 19);
            this.rollTheDiceButton.TabIndex = 43;
            this.rollTheDiceButton.Text = "Roll the dice!";
            this.rollTheDiceButton.UseVisualStyleBackColor = true;
            this.rollTheDiceButton.Click += new System.EventHandler(this.rollTheDiceButton_Click);
            // 
            // label26
            // 
            this.label26.Location = new System.Drawing.Point(127, 436);
            this.label26.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(44, 30);
            this.label26.TabIndex = 51;
            this.label26.Text = "Wound fails";
            // 
            // failedWoundsBox
            // 
            this.failedWoundsBox.Location = new System.Drawing.Point(98, 442);
            this.failedWoundsBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.failedWoundsBox.Name = "failedWoundsBox";
            this.failedWoundsBox.Size = new System.Drawing.Size(26, 20);
            this.failedWoundsBox.TabIndex = 50;
            this.failedWoundsBox.Text = "0";
            // 
            // label27
            // 
            this.label27.Location = new System.Drawing.Point(127, 406);
            this.label27.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(58, 30);
            this.label27.TabIndex = 49;
            this.label27.Text = "Wound successes";
            // 
            // successfulWoundsBox
            // 
            this.successfulWoundsBox.Location = new System.Drawing.Point(98, 412);
            this.successfulWoundsBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.successfulWoundsBox.Name = "successfulWoundsBox";
            this.successfulWoundsBox.Size = new System.Drawing.Size(26, 20);
            this.successfulWoundsBox.TabIndex = 48;
            this.successfulWoundsBox.Text = "0";
            // 
            // label28
            // 
            this.label28.Location = new System.Drawing.Point(307, 436);
            this.label28.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(54, 30);
            this.label28.TabIndex = 59;
            this.label28.Text = "Extra damage";
            // 
            // remainingDamageBox
            // 
            this.remainingDamageBox.Location = new System.Drawing.Point(278, 442);
            this.remainingDamageBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.remainingDamageBox.Name = "remainingDamageBox";
            this.remainingDamageBox.Size = new System.Drawing.Size(26, 20);
            this.remainingDamageBox.TabIndex = 58;
            this.remainingDamageBox.Text = "0";
            // 
            // label29
            // 
            this.label29.Location = new System.Drawing.Point(307, 406);
            this.label29.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(54, 30);
            this.label29.TabIndex = 57;
            this.label29.Text = "Models killed";
            // 
            // modelsKilledBox
            // 
            this.modelsKilledBox.Location = new System.Drawing.Point(278, 412);
            this.modelsKilledBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.modelsKilledBox.Name = "modelsKilledBox";
            this.modelsKilledBox.Size = new System.Drawing.Size(26, 20);
            this.modelsKilledBox.TabIndex = 56;
            this.modelsKilledBox.Text = "0";
            // 
            // label30
            // 
            this.label30.Location = new System.Drawing.Point(218, 436);
            this.label30.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(34, 30);
            this.label30.TabIndex = 55;
            this.label30.Text = "Save fails";
            // 
            // failedSavesBox
            // 
            this.failedSavesBox.Location = new System.Drawing.Point(189, 442);
            this.failedSavesBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.failedSavesBox.Name = "failedSavesBox";
            this.failedSavesBox.Size = new System.Drawing.Size(26, 20);
            this.failedSavesBox.TabIndex = 54;
            this.failedSavesBox.Text = "0";
            // 
            // label31
            // 
            this.label31.Location = new System.Drawing.Point(218, 406);
            this.label31.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(61, 30);
            this.label31.TabIndex = 53;
            this.label31.Text = "Save successes";
            // 
            // successfulSavesBox
            // 
            this.successfulSavesBox.Location = new System.Drawing.Point(189, 412);
            this.successfulSavesBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.successfulSavesBox.Name = "successfulSavesBox";
            this.successfulSavesBox.Size = new System.Drawing.Size(26, 20);
            this.successfulSavesBox.TabIndex = 52;
            this.successfulSavesBox.Text = "0";
            // 
            // openLoginButton
            // 
            this.openLoginButton.Location = new System.Drawing.Point(52, 468);
            this.openLoginButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.openLoginButton.Name = "openLoginButton";
            this.openLoginButton.Size = new System.Drawing.Size(70, 27);
            this.openLoginButton.TabIndex = 60;
            this.openLoginButton.Text = "Open login";
            this.openLoginButton.UseVisualStyleBackColor = true;
            this.openLoginButton.Click += new System.EventHandler(this.openLoginButton_Click);
            // 
            // openDiceRollerButton
            // 
            this.openDiceRollerButton.Location = new System.Drawing.Point(196, 468);
            this.openDiceRollerButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.openDiceRollerButton.Name = "openDiceRollerButton";
            this.openDiceRollerButton.Size = new System.Drawing.Size(142, 27);
            this.openDiceRollerButton.TabIndex = 61;
            this.openDiceRollerButton.Text = "Open simple dice roller";
            this.openDiceRollerButton.UseVisualStyleBackColor = true;
            this.openDiceRollerButton.Click += new System.EventHandler(this.openDiceRollerButton_Click);
            // 
            // successfulHitsBox
            // 
            this.successfulHitsBox.Location = new System.Drawing.Point(9, 412);
            this.successfulHitsBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.successfulHitsBox.Name = "successfulHitsBox";
            this.successfulHitsBox.Size = new System.Drawing.Size(26, 20);
            this.successfulHitsBox.TabIndex = 44;
            this.successfulHitsBox.Text = "0";
            // 
            // label25
            // 
            this.label25.Location = new System.Drawing.Point(38, 436);
            this.label25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(34, 30);
            this.label25.TabIndex = 47;
            this.label25.Text = "Hit fails";
            // 
            // failedHitsBox
            // 
            this.failedHitsBox.Location = new System.Drawing.Point(9, 442);
            this.failedHitsBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.failedHitsBox.Name = "failedHitsBox";
            this.failedHitsBox.Size = new System.Drawing.Size(26, 20);
            this.failedHitsBox.TabIndex = 46;
            this.failedHitsBox.Text = "0";
            // 
            // label24
            // 
            this.label24.Location = new System.Drawing.Point(38, 406);
            this.label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(54, 30);
            this.label24.TabIndex = 45;
            this.label24.Text = "Hit successes";
            // 
            // feelNoPainBox
            // 
            this.feelNoPainBox.Location = new System.Drawing.Point(208, 363);
            this.feelNoPainBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.feelNoPainBox.Name = "feelNoPainBox";
            this.feelNoPainBox.Size = new System.Drawing.Size(98, 20);
            this.feelNoPainBox.TabIndex = 63;
            this.feelNoPainBox.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(208, 349);
            this.label32.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(65, 13);
            this.label32.TabIndex = 62;
            this.label32.Text = "Feel no pain";
            // 
            // MainAttackCalculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 497);
            this.Controls.Add(this.feelNoPainBox);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.openDiceRollerButton);
            this.Controls.Add(this.openLoginButton);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.remainingDamageBox);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.modelsKilledBox);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.failedSavesBox);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.successfulSavesBox);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.failedWoundsBox);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.successfulWoundsBox);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.failedHitsBox);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.successfulHitsBox);
            this.Controls.Add(this.rollTheDiceButton);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.saveRerollModeDropdown);
            this.Controls.Add(this.inCoverTickBox);
            this.Controls.Add(this.invulnSaveBox);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.modelWoundsBox);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.saveModifierBox);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.saveBox);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.toughnessBox);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.woundRerollModeDropdown);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.criticalWoundEffectDropdown);
            this.Controls.Add(this.criticalWoundBox);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.woundModifierBox);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.hitRerollModeDropdown);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.criticalHitEffectDropdown);
            this.Controls.Add(this.criticalHitBox);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.hitModifierBox);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.damageBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.apBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.ballisticsWeaponsSkillBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.strengthBox);
            this.Controls.Add(this.numAttacksBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "MainAttackCalculator";
            this.Text = "Main Attack Calculator";
            ((System.ComponentModel.ISupportInitialize)(this.numAttacksBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.strengthBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ballisticsWeaponsSkillBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.apBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.damageBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hitModifierBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.criticalHitBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.criticalWoundBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.woundModifierBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saveBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.toughnessBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.modelWoundsBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saveModifierBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.invulnSaveBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.feelNoPainBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private NumericUpDown numAttacksBox;
        private NumericUpDown strengthBox;
        private NumericUpDown ballisticsWeaponsSkillBox;
        private Label label4;
        private NumericUpDown apBox;
        private Label label5;
        private NumericUpDown damageBox;
        private Label label6;
        private Label label7;
        private NumericUpDown hitModifierBox;
        private Label label8;
        private NumericUpDown criticalHitBox;
        private Label label9;
        private ComboBox criticalHitEffectDropdown;
        private Label label10;
        private Label label11;
        private ComboBox hitRerollModeDropdown;
        private Label label12;
        private Label label13;
        private ComboBox woundRerollModeDropdown;
        private Label label14;
        private ComboBox criticalWoundEffectDropdown;
        private NumericUpDown criticalWoundBox;
        private Label label15;
        private NumericUpDown woundModifierBox;
        private Label label16;
        private Label label17;
        private NumericUpDown saveBox;
        private Label label18;
        private NumericUpDown toughnessBox;
        private Label label19;
        private NumericUpDown modelWoundsBox;
        private Label label20;
        private NumericUpDown saveModifierBox;
        private Label label21;
        private NumericUpDown invulnSaveBox;
        private Label label22;
        private CheckBox inCoverTickBox;
        private Label label23;
        private ComboBox saveRerollModeDropdown;
        private Button rollTheDiceButton;
        private Label label26;
        private TextBox failedWoundsBox;
        private Label label27;
        private TextBox successfulWoundsBox;
        private Label label28;
        private TextBox remainingDamageBox;
        private Label label29;
        private TextBox modelsKilledBox;
        private Label label30;
        private TextBox failedSavesBox;
        private Label label31;
        private TextBox successfulSavesBox;
        private Button openLoginButton;
        private Button openDiceRollerButton;
        private TextBox successfulHitsBox;
        private Label label25;
        private TextBox failedHitsBox;
        private Label label24;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private NumericUpDown feelNoPainBox;
        private Label label32;
    }
}