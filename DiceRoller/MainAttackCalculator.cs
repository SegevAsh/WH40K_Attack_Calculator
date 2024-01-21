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

        // this method is called whenever the open dice roller button is clicked, because
        // it was added to the list of functions which are called for that event in the GUI code
        private void openDiceRollerButton_Click(object sender, EventArgs e)
        {
            // this opens a new SimpleDiceRoller window
            Form simpleDiceRoller = new SimpleDiceRoller();
            simpleDiceRoller.Show();
            System.Diagnostics.Debug.WriteLine("open dice roller button");
        }

        // this method is called whenever the open login button is clicked
        private void openLoginButton_Click(object sender, EventArgs e)
        {
            // this opens are new LoginWindow window
            Form loginWindow = new LoginWindow();
            loginWindow.Show(); 
            System.Diagnostics.Debug.WriteLine("open login button");
        }

        // when the "Roll the dice!" button is clicked, this function is called.
        private void rollTheDiceButton_Click(object sender, EventArgs e)
        {
            // initialising variables and setting them to be the values of the corresponding
            // input boxes the reason for casting to int is because the variables need to be
            // stored as integers as previously explained, but by default the winforms library
            // stores the number inputs as decimals (not floats, doubles or reals, the data
            // type is named decimal)
            int numOfAttacks = Convert.ToInt32(numAttacksBox.Value);
            // input validation; ensure numOfAttacks is 1 or greater, this could cause issues
            // later in the algorithm otherwise. this is the same reason for all the other
            // input validation checks.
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
            // calling the CalculateAttack method with the input information and placing
            // the resulting information into results. 
            // int[] results = CalculateAttack(numOfAttacks, ballisticsWeaponsSkill, strength, ap, damage, hitModifier, criticalHit, criticalHitEffect,
            //    hitRerollMode, woundModifier, criticalWound, criticalWoundEffect, woundRerollMode, toughness, save, saveModifier, inCover, invulnSave,
            //    saveRerollMode, modelWounds, feelNoPain);

            // then, call DisplayResults and give it the calculated results to display to the user.
            //DisplayResults(results);
        }

        // this method takes in all the input information and outputs the random results it calculated
        int[] CalculateAttack(int numOfAttacks, int ballisticsWeaponsSkill, int strength,
            int ap, int damage, int hitModifier, int criticalHit, int criticalHitEffect,
            int hitRerollMode, int woundModifier, int criticalWound, int criticalWoundEffect,
            int woundRerollMode, int toughness, int save, int saveModifier, int inCover,
            int invulnSave, int saveRerollMode, int modelWounds, int feelNoPain)
        {
            //successfulHitsBox.Text = RandomNumberGenerator.RandomNumber().ToString();
            // these variables are local because they are not used anywhere else and it is best to have as many variables as possible be local as it makes the program more maintainable 
            // successful and failed hits are used to keep track of the values they represent so they can be used later
            int successfulHits = 0;
            int failedHits = 0;
            // mortalWounds keeps track of all the generated mortal wounds across the attack sequence, at the end they must be applied.
            int mortalWounds = 0;
            // this will be used to store the value of a roll so that it can be checked against multiple conditions in multiple places in the algorithm
            int roll = 0;
            // begin the loop which will loop for each attack because there are supposed to be as many initial hit rolls as there are attacks
            for (int rollCounter = 0; rollCounter < numOfAttacks; rollCounter++)
            {
                // get a random number
                roll = RandomNumberGenerator.RandomNumber();
                // check if the random number was above the minimum minus its modifier. The reason it is minus the modifier and not plus is because if the modifier is positive, this means it is supposed to make success more likely, which is achieved by making the minimum number lower.
                if (roll >= ballisticsWeaponsSkill - hitModifier)
                {
                    // if the roll succeeded, then add 1 to the number of successful hits so that they can be tracked and later displayed to the user.
                    successfulHits++;
                    // check if the roll was a crit, this check is here because there is no point in checking for a critical hit if the initial hit roll failed; it is impossible in Warhammer to fail a roll yet it is still a crit.
                    if (roll >= criticalHit)
                    {
                        // if the roll was a crit, then apply the relevant critcal hit effect.
                        switch (criticalHitEffect)
                        {
                            // 0 represents Hit explodes, which just means that an extra success is generated.
                            case 0:
                                successfulHits++;
                                break;
                            // 1 represents Additional mortal wound, so add an extra mortal wound to the count.
                            case 1:
                                mortalWounds++;
                                break;
                        }
                    }
                }
                else
                {
                    // if the hit roll failed, then do not immediately add a hit fail; the program may be able to reroll the hit to try again.
                    switch (hitRerollMode)
                    {
                        // 0 means No rerolls, so add a new failed hit
                        case 0:
                            failedHits++;
                            break;
                        // 1 means Hit rolls of 1, so first check if the hit roll was 1.
                        case 1:
                            if (roll == 1)
                            {
                                // if the hit roll was 1, then reroll. This is the same code for rolling a hit as above, so it is not commented again.
                                roll = RandomNumberGenerator.RandomNumber();
                                if (roll >= ballisticsWeaponsSkill - hitModifier)
                                {
                                    successfulHits++;
                                    if (roll >= criticalHit)
                                    {
                                        switch (criticalHitEffect)
                                        {
                                            case 0:
                                                successfulHits++;
                                                break;
                                            case 1:
                                                mortalWounds++;
                                                break;
                                        }
                                    }
                                }
                                else
                                {
                                    failedHits++;
                                }
                            }
                            else
                            {
                                // if the initial hit roll was not a 1, then do not reroll and instead add 1 to failed hits.
                                failedHits++;
                            }
                            break;
                        // 2 means Failed hit rolls, so no need to check for anything before rerolling as the program only gets here if the roll failed.
                        case 2:
                            // this code for rolling a hit is the same as above, so it is not commented again.
                            roll = RandomNumberGenerator.RandomNumber();
                            if (roll >= ballisticsWeaponsSkill - hitModifier)
                            {
                                successfulHits++;
                                if (roll >= criticalHit)
                                {
                                    switch (criticalHitEffect)
                                    {
                                        case 0:
                                            successfulHits++;
                                            break;
                                        case 1:
                                            mortalWounds++;
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                failedHits++;
                            }
                            break;
                    }
                }
            }

            // successful and failed wounds are initialised here to keep track of their respective values so that they can be used later
            int successfulWounds = 0;
            int failedWounds = 0;
            // minWound is initialised here so it can be set and later used as the minimum value for a wound roll.
            int minWound = 0;

            // the minimum wound roll value, in Warhammer, depends on the relationship between the strength of the attacker and the toughness of the defender.
            if (toughness >= strength * 2)
            {
                // if the toughness is twice or more than the strength, the minimum value to roll is 6.
                minWound = 6;
            }
            else if (toughness > strength)
            {
                // if the toughness is not twice the strength, but just more than it, the minimum value is 5.
                minWound = 5;
            }
            else if (toughness == strength)
            {
                // if the toughness and strength are equal, the minimum value is 4
                minWound = 4;
            }
            else if (strength >= toughness * 2)
            {
                // if the strength is twice or more than the toughness, the value is 2
                minWound = 2;
            }
            else if (strength < toughness)
            {
                // if the strength is not twice the toughness, just greater than it, the value is 3.
                minWound = 3;
            }
            // begin the wound roll loop. There are supposed to be as many wound rolls as there were successful hits.
            for (int rollCounter = 0; rollCounter < successfulHits; rollCounter++)
            {
                // this code is identical to the code for the hit roll, apart from the critical hits and the fact that wherever it said "hit", here it says "wound". So, I have not commented anything here but the critical wound effect.
                roll = RandomNumberGenerator.RandomNumber();
                if (roll >= minWound - woundModifier)
                {
                    successfulWounds++;
                    if (roll >= criticalWound)
                    {
                        switch (criticalWoundEffect)
                        {
                            // there is only one possibility for the critical wound effect, that being generating an additional mortal wound. This check is still here for future proofing, incase Games Workshop add a new possibility here.
                            case 0:
                                mortalWounds++;
                                break;
                        }
                    }
                }
                else
                {
                    switch (woundRerollMode)
                    {
                        case 0:
                            failedWounds++;
                            break;
                        case 1:
                            if (roll == 1)
                            {
                                roll = RandomNumberGenerator.RandomNumber();
                                if (roll >= minWound - woundModifier)
                                {
                                    successfulWounds++;
                                    if (roll >= criticalWound)
                                    {
                                        switch (criticalWoundEffect)
                                        {
                                            case 0:
                                                mortalWounds++;
                                                break;
                                        }
                                    }
                                }
                                else
                                {
                                    failedWounds++;
                                }
                            }
                            else
                            {
                                failedWounds++;
                            }
                            break;
                        case 2:
                            roll = RandomNumberGenerator.RandomNumber();
                            if (roll >= minWound + woundModifier)
                            {
                                successfulWounds++;
                                if (roll >= criticalWound)
                                {
                                    switch (criticalWoundEffect)
                                    {
                                        case 0:
                                            mortalWounds++;
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                failedWounds++;
                            }
                            break;
                    }
                }
            }

            // these variables are here to keep track of the successful and failed saves so they can be used later.
            int successfulSaves = 0;
            int failedSaves = 0;
            // this variable is initialised here so it can be set and later used
            int saveToUse = 0;
            // here the algorithm decides which save to use, either the invulnerable save or the regular one. Invulnerable saves aren’t affected by armour penetration, but also do not get any positive modifiers. So, the algorithm needs to decide which is better; the invulnerable save, or the regular save but with all the positive and negative modifiers.
            // the reason why ap is added rather than taken away like everything else is because ap is a negative modifier; the larger ap is the harder it is to succeed in the save roll, so it being added raises the minimum making it less likely to be rolled.
            if (invulnSave < save + ap - saveModifier - inCover)
            {
                // if the invulnerable save is lower than the regular save plus all the modifiers, then use it as a random number is more likely to be more than it.
                saveToUse = invulnSave;
            }
            else
            {
                // otherwise use the regular save with all the modifiers.
                saveToUse = save + ap - saveModifier - inCover;
            }
            // the loop needs to roll as many dice as there were successful wounds
            for (int rollCounter = 0; rollCounter < successfulWounds; rollCounter++)
            {
                // this code is identical to the code for rolling wounds and hits, except it says "save" everywhere instead of "hit" or "wound". The other difference is that there is no critical save check, this is because in Warhammer there is no such thing as a critical save.
                roll = RandomNumberGenerator.RandomNumber();
                if (roll >= saveToUse)
                {
                    successfulSaves++;
                }
                else
                {
                    switch (saveRerollMode)
                    {
                        case 0:
                            failedSaves++;
                            break;
                        case 1:
                            if (roll == 1)
                            {
                                roll = RandomNumberGenerator.RandomNumber();
                                if (roll >= saveToUse)
                                {
                                    successfulSaves++;
                                }
                                else
                                {
                                    failedSaves++;
                                }
                            }
                            break;
                        case 2:
                            roll = RandomNumberGenerator.RandomNumber();
                            if (roll >= saveToUse)
                            {
                                successfulSaves++;
                            }
                            else
                            {
                                failedSaves++;
                            }
                            break;
                    }
                }
            }

            // remainingHealth will be used to keep track of the health of the model currently being attacked between attacks
            int remainingHealth = modelWounds;
            // modelskilled and remainingdamage store information which is later displayed to the user
            int modelsKilled = 0;
            int remainingDamage = 0;
            // first the algorithm resolves the regular attacks, it loops for however many failed saves there were as a succeeded save means the attack was blocked.
            for (int rollCounter = 0; rollCounter < failedSaves; rollCounter++)
            {
                // here it loops for each point of damage the attack does, because of how feel no pain works in Warhammer. Feel no pain is rolled for each point of damage an attack does, to see if the damage is negated. If the feel no pain succeeds for that point of damage, that point is blocked.
                for (int damagePointCounter = 0; damagePointCounter < damage; damagePointCounter++)
                {
                    // roll a die and see if it was less than feel no pain; if it failed the roll.
                    roll = RandomNumberGenerator.RandomNumber();
                    if (roll < feelNoPain)
                    {
                        // if it failed, then apply the damage. Nothing happens if the roll succeeds because it just means the damage was blocked.
                        remainingHealth--;
                    }

                    // check if the model currently being attacked has been killed.
                    if (remainingHealth <= 0)
                    {
                        // if the model was killed, increase the counter
                        modelsKilled++;
                        // and reset its health, effectively switching to the next one.
                        remainingHealth = modelWounds;
                    }

                    // check if this is the last attack
                    if (rollCounter == failedSaves - 1)
                    {
                        // if it is, then save the remaining damage to be dealt even if it didnt kill a model, so that the players using the program can apply the damage to the model in the real game.
                        remainingDamage = modelWounds - remainingHealth;
                    }
                }
            }
            // next loop through any mortal wounds which were generated. This is a separate loop as while attacks can do any amount of damage, mortal wounds are 1 point of damage per mortal wound. As well as this, they are not affected by save rolls.
            for (int mortalWoundCounter = 0; mortalWoundCounter < mortalWounds; mortalWoundCounter++)
            {
                // no need to loop through every point of damage as mortal wounds do one point of damage each. However, they can still be blocked by feel no pain, so this must be checked in the same way as regular attacks.
                roll = RandomNumberGenerator.RandomNumber();
                if (roll < feelNoPain)
                {
                    remainingHealth--;
                }

                // check if the model has been killed, and if so perform the same actions as if it was killed by a regular attack, as seen above.
                if (remainingHealth <= 0)
                {
                    modelsKilled++;
                    remainingHealth = modelWounds;
                }

                // check if this is the last mortal wound to be applied, if so, perform the same actions as though it was the last attack to be dealt.
                if (mortalWoundCounter == mortalWounds - 1)
                {
                    remainingDamage = modelWounds - remainingHealth;
                }
            }

            // initialise a list of integers, results, to store the information that was calculated along the path of the algorithm.
            int[] results = new int[0];
            results.Append(successfulHits);
            results.Append(failedHits);
            results.Append(successfulWounds);
            results.Append(failedWounds);
            results.Append(successfulSaves);
            results.Append(failedSaves);
            results.Append(modelsKilled);
            results.Append(remainingDamage);
            //successfulHitsBox.Text = RandomNumberGenerator.RandomNumber().ToString();
            // finally, return the results.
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