using EmeraudeCombat;
using Xunit;

public class UniqueRulesTests
{
    [Fact]
    public void Range_gives_its_top() => Assert.Equal(25f, UniqueRules.MaxRoll(20f, 25f, 0.5f), 3);

    [Fact]
    public void Top_not_on_a_step_stays_reachable() => Assert.Equal(9f, UniqueRules.MaxRoll(5f, 10f, 2f), 3);

    [Fact]
    public void No_increment_keeps_min() => Assert.Equal(3f, UniqueRules.MaxRoll(3f, 8f, 0f), 3);

    [Fact]
    public void Float_steps_do_not_lose_the_last_one() => Assert.Equal(0.3f, UniqueRules.MaxRoll(0.1f, 0.3f, 0.1f), 3);

    [Fact]
    public void Inverted_range_keeps_min() => Assert.Equal(5f, UniqueRules.MaxRoll(5f, 2f, 1f), 3);
}
