using System.Windows.Forms;
using System;
using System.Linq;

namespace DiceRoller
{
    public partial class MainAttackCalculator : Form
    {
        public MainAttackCalculator()
        {
            InitializeComponent();
        }

        private void openDiceRollerButton_Click(object sender, EventArgs e)
        {
            Form simpleDiceRoller = new SimpleDiceRoller();
            simpleDiceRoller.Show();
        }

        private void openLoginButton_Click(object sender, EventArgs e)
        {
            Form loginWindow = new LoginWindow();
            loginWindow.Show();
        }

        // when the "Roll the dice!" button is clicked, this function is called.
        private void rollTheDiceButton_Click(object sender, EventArgs e)
        {
            // initialising variables and setting them to be the values of the corresponding input boxes
            // the reason for casting to int is because the variables need to be stored as integers as previously explained, but by default the
            //winforms library stores the number inputs as decimals (not floats, doubles or reals, the data type is named decimal)
            int numOfAttacks = Convert.ToInt32(numAttacksBox.Value);
            // input validation; ensure numOfAttacks is 1 or greater, this could cause issues later in the algorithm otherwise. this is the same reason
            //for all the other input validation checks.
            if (numOfAttacks < 1)
            {
                numOfAttacks = 1;
            }
            int ballisticsWeaponsSkill = Convert.ToInt32(ballisticsWeaponsSkillBox.Value);
            int strength = Convert.ToInt32(strengthBox.Value);
            int ap = Convert.ToInt32(apBox.Value);
            int damage = Convert.ToInt32(numAttacksBox.Value);
            if (damage < 1)
            {
                damage = 1;
            }
            int hitModifier = Convert.ToInt32(hitModifierBox.Value);
            int criticalHit = Convert.ToInt32(criticalHitBox.Value);
            int criticalHitEffect = criticalHitEffectDropdown.SelectedIndex;
            int hitRerollMode = hitRerollModeDropdown.SelectedIndex;
            int woundModifier = Convert.ToInt32(woundModifierBox.Value);
            int criticalWound = Convert.ToInt32(criticalWoundBox.Value);
            int criticalWoundEffect = criticalWoundEffectDropdown.SelectedIndex;
            int woundRerollMode = woundRerollModeDropdown.SelectedIndex;
            int toughness = Convert.ToInt32(toughnessBox.Value);
            int save = Convert.ToInt32(saveBox.Value);
            int saveModifier = Convert.ToInt32(saveModifierBox.Value);
            int inCover = Convert.ToInt32(inCoverTickBox.Checked);
            int invulnSave = Convert.ToInt32(invulnSaveBox.Value);
            int saveRerollMode = saveRerollModeDropdown.SelectedIndex;
            int modelWounds = Convert.ToInt32(modelWoundsBox.Value);
            if (modelWounds < 1)
            {
                modelWounds = 1;
            }
            int feelNoPain = Convert.ToInt32(feelNoPainBox.Value);
            int[] results = CalculateAttack(numOfAttacks, ballisticsWeaponsSkill, strength, ap, damage, hitModifier, criticalHit, criticalHitEffect,
                hitRerollMode, woundModifier, criticalWound, criticalWoundEffect, woundRerollMode, toughness, save, saveModifier, inCover, invulnSave,
                saveRerollMode, modelWounds, feelNoPain);
            //DisplayResults(results);
        }

        int[] CalculateAttack(int numOfAttacks, int ballisticsWeaponsSkill, int strength,
            int ap, int damage, int hitModifier, int criticalHit, int criticalHitEffect,
            int hitRerollMode, int woundModifier, int criticalWound, int criticalWoundEffect,
            int woundRerollMode, int toughness, int save, int saveModifier, int inCover,
            int invulnSave, int saveRerollMode, int modelWounds, int feelNoPain)
        {
            ////successfulHitsBox.Text = RandomNumberGenerator.RandomNumber().ToString();
            //int successfulHits = 0;
            //int failedHits = 0;
            //int mortalWounds = 0;
            //int roll = 0;
            //for (int rollCounter = 0; rollCounter < numOfAttacks; rollCounter++)
            //{
            //    roll = RandomNumberGenerator.RandomNumber();
            //    if (roll >= ballisticsWeaponsSkill - hitModifier)
            //    {
            //        successfulHits++;
            //        if (roll >= criticalHit)
            //        {
            //            switch (criticalHitEffect)
            //            {
            //                case 0:
            //                    successfulHits++;
            //                    break;
            //                case 1:
            //                    mortalWounds++;
            //                    break;
            //            }
            //        }
            //    }
            //    else
            //    {
            //        switch (hitRerollMode)
            //        {
            //            case 0:
            //                failedHits++;
            //                break;
            //            case 1:
            //                if (roll == 1)
            //                {
            //                    roll = RandomNumberGenerator.RandomNumber();
            //                    if (roll >= ballisticsWeaponsSkill - hitModifier)
            //                    {
            //                        successfulHits++;
            //                        if (roll >= criticalHit)
            //                        {
            //                            switch (criticalHitEffect)
            //                            {
            //                                case 0:
            //                                    successfulHits++;
            //                                    break;
            //                                case 1:
            //                                    mortalWounds++;
            //                                    break;
            //                            }
            //                        }
            //                    }
            //                    else
            //                    {
            //                        failedHits++;
            //                    }
            //                }
            //                else
            //                {
            //                    failedHits++;
            //                }
            //                break;
            //            case 2:
            //                roll = RandomNumberGenerator.RandomNumber();
            //                if (roll >= ballisticsWeaponsSkill - hitModifier)
            //                {
            //                    successfulHits++;
            //                    if (roll >= criticalHit)
            //                    {
            //                        switch (criticalHitEffect)
            //                        {
            //                            case 0:
            //                                successfulHits++;
            //                                break;
            //                            case 1:
            //                                mortalWounds++;
            //                                break;
            //                        }
            //                    }
            //                }
            //                else
            //                {
            //                    failedHits++;
            //                }
            //                break;
            //        }
            //    }
            //}

            //int successfulWounds = 0;
            //int failedWounds = 0;
            //int minWound = 0;

            //if (toughness > strength * 2)
            //{
            //    minWound = 6;
            //}
            //else if (toughness > strength)
            //{
            //    minWound = 5;
            //}
            //else if (toughness == strength)
            //{
            //    minWound = 4;
            //}
            //else if (toughness * 2 < strength)
            //{
            //    minWound = 2;
            //}
            //else if (toughness < strength)
            //{
            //    minWound = 3;
            //}

            //for (int rollCounter = 0; rollCounter < successfulHits; rollCounter++)
            //{
            //    roll = RandomNumberGenerator.RandomNumber();
            //    if (roll >= minWound - woundModifier)
            //    {
            //        successfulWounds++;
            //        if (roll >= criticalWound)
            //        {
            //            switch (criticalWoundEffect)
            //            {
            //                case 0:
            //                    mortalWounds++;
            //                    break;
            //            }
            //        }
            //    }
            //    else
            //    {
            //        switch (woundRerollMode)
            //        {
            //            case 0:
            //                failedWounds++;
            //                break;
            //            case 1:
            //                if (roll == 1)
            //                {
            //                    roll = RandomNumberGenerator.RandomNumber();
            //                    if (roll >= minWound - woundModifier)
            //                    {
            //                        successfulWounds++;
            //                        if (roll >= criticalWound)
            //                        {
            //                            switch (criticalWoundEffect)
            //                            {
            //                                case 0:
            //                                    mortalWounds++;
            //                                    break;
            //                            }
            //                        }
            //                    }
            //                    else
            //                    {
            //                        failedWounds++;
            //                    }
            //                }
            //                else
            //                {
            //                    failedWounds++;
            //                }
            //                break;
            //            case 2:
            //                roll = RandomNumberGenerator.RandomNumber();
            //                if (roll >= minWound + woundModifier)
            //                {
            //                    successfulWounds++;
            //                    if (roll >= criticalWound)
            //                    {
            //                        switch (criticalWoundEffect)
            //                        {
            //                            case 0:
            //                                mortalWounds++;
            //                                break;
            //                        }
            //                    }
            //                }
            //                else
            //                {
            //                    failedWounds++;
            //                }
            //                break;
            //        }
            //    }
            //}

            //int successfulSaves = 0;
            //int failedSaves = 0;
            //int saveToUse = 0;
            //if (invulnSave < save + ap - saveModifier - inCover)
            //{
            //    saveToUse = invulnSave;
            //}
            //else
            //{
            //    saveToUse = save + ap - saveModifier - inCover;
            //}
            //for (int rollCounter = 0; rollCounter < successfulWounds; rollCounter++)
            //{
            //    roll = RandomNumberGenerator.RandomNumber();
            //    if (roll >= saveToUse)
            //    {
            //        successfulSaves++;
            //    }
            //    else
            //    {
            //        switch (saveRerollMode)
            //        {
            //            case 0:
            //                failedSaves++;
            //                break;
            //            case 1:
            //                if (roll == 1)
            //                {
            //                    roll = RandomNumberGenerator.RandomNumber();
            //                    if (roll >= saveToUse)
            //                    {
            //                        successfulSaves++;
            //                    }
            //                    else
            //                    {
            //                        failedSaves++;
            //                    }
            //                }
            //                break;
            //            case 2:
            //                roll = RandomNumberGenerator.RandomNumber();
            //                if (roll >= saveToUse)
            //                {
            //                    successfulSaves++;
            //                }
            //                else
            //                {
            //                    failedSaves++;
            //                }
            //                break;
            //        }
            //    }
            //}

            //int remainingHealth = modelWounds;
            //int modelsKilled = 0;
            //int remainingDamage = 0;
            //for (int rollCounter = 0; rollCounter < failedSaves; rollCounter++)
            //{
            //    for (int damagePointCounter = 0; damagePointCounter < damage; damagePointCounter++)
            //    {
            //        roll = RandomNumberGenerator.RandomNumber();
            //        if (roll < feelNoPain)
            //        {
            //            remainingHealth--;
            //        }

            //        if (remainingHealth <= 0)
            //        {
            //            modelsKilled++;
            //            remainingHealth = modelWounds;
            //        }

            //        if (rollCounter == failedSaves - 1)
            //        {
            //            remainingDamage = modelWounds - remainingHealth;
            //        }
            //    }
            //}
            //for (int mortalWoundCounter = 0; mortalWoundCounter < mortalWounds; mortalWoundCounter++)
            //{
            //    roll = RandomNumberGenerator.RandomNumber();
            //    if (roll < feelNoPain)
            //    {
            //        remainingHealth--;
            //    }

            //    if (remainingHealth <= 0)
            //    {
            //        modelsKilled++;
            //        remainingHealth = modelWounds;
            //    }

            //    if (mortalWoundCounter == mortalWounds - 1)
            //    {
            //        remainingDamage = modelWounds - remainingHealth;
            //    }
            //}

            int[] results = new int[0];
            //results.Append(successfulHits);
            //results.Append(failedHits);
            //results.Append(successfulWounds);
            //results.Append(failedWounds);
            //results.Append(successfulSaves);
            //results.Append(failedSaves);
            //results.Append(modelsKilled);
            //results.Append(remainingDamage);
            successfulHitsBox.Text = RandomNumberGenerator.RandomNumber().ToString();
            return results;
        }

        void DisplayResults(int[] results)
        {
            successfulHitsBox.Text = results[0].ToString();
            failedHitsBox.Text = results[1].ToString();
            successfulWoundsBox.Text = results[2].ToString();
            failedWoundsBox.Text = results[3].ToString();
            successfulSavesBox.Text = results[4].ToString();
            failedSavesBox.Text = results[5].ToString();
            modelsKilledBox.Text = results[6].ToString();
            remainingDamageBox.Text = results[7].ToString();
        }
    }
}