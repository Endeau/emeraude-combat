using EmeraudeCombat;
using Xunit;

public class ParryRulesTests
{
    [Fact]
    public void Parry_keeps_a_small_push() => Assert.Equal(0.3f, ParryRules.PushbackFactor(true, false, 30f, 0f), 3);

    [Fact]
    public void Perfect_parry_does_not_push() => Assert.Equal(0f, ParryRules.PushbackFactor(true, true, 30f, 0f), 3);

    [Fact]
    public void Broken_guard_pushes_like_the_game() => Assert.Equal(1f, ParryRules.PushbackFactor(false, true, 30f, 0f), 3);

    [Fact]
    public void Negative_setting_means_no_push() => Assert.Equal(0f, ParryRules.PushbackFactor(true, false, -10f, 0f), 3);
}
