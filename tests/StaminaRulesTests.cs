using EmeraudeCombat;
using Xunit;

public class StaminaRulesTests
{
    // Formules du jeu (Player.OnJump / GetDodgeStaminaUse / CheckRun).
    static float JumpOrDodgeCost(float baseCost, float movement, float modifier) => baseCost - baseCost * movement + baseCost * modifier;

    static float RunDrain(float baseDrain, float movement, float runModifier)
    {
        float drain = baseDrain;
        drain -= drain * movement;
        drain += drain * runModifier;
        return drain;
    }

    [Fact]
    public void Iron_armor_and_sledge_jump_costs_the_base_amount()
    {
        // Armure et jambières en fer (−5 % ×2), masse de fer (−15 %) : −25 %.
        float movement = -0.25f;
        float modifier = StaminaRules.AdditiveModifier(0f, movement);
        Assert.Equal(10f, JumpOrDodgeCost(10f, movement, modifier), 3);
    }

    [Fact]
    public void Dodge_keeps_its_own_reduction()
    {
        // Panoplie avec −20 % au coût de roulade, et −10 % de vitesse : seule la réduction compte.
        float movement = -0.10f;
        float modifier = StaminaRules.AdditiveModifier(-0.20f, movement);
        Assert.Equal(12f, JumpOrDodgeCost(15f, movement, modifier), 3);
    }

    [Fact]
    public void Run_with_penalty_drains_like_without()
    {
        float movement = -0.25f;
        float run = StaminaRules.RunModifier(0f, movement);
        Assert.Equal(10f, RunDrain(10f, movement, run), 3);
    }

    [Fact]
    public void Run_keeps_its_own_modifier()
    {
        // Panoplie Deep North (−10 % à la course) et −5 % de vitesse : 10 × 0,9 = 9.
        float movement = -0.05f;
        float run = StaminaRules.RunModifier(-0.10f, movement);
        Assert.Equal(9f, RunDrain(10f, movement, run), 3);
    }

    [Fact]
    public void Speed_bonus_still_lowers_the_costs()
    {
        // Fenring complète : +6 % de vitesse, comme dans le jeu de base.
        float movement = 0.06f;
        Assert.Equal(0f, StaminaRules.AdditiveModifier(0f, movement));
        Assert.Equal(-0.1f, StaminaRules.RunModifier(-0.1f, movement));
        Assert.Equal(9.4f, JumpOrDodgeCost(10f, movement, StaminaRules.AdditiveModifier(0f, movement)), 3);
    }
}
