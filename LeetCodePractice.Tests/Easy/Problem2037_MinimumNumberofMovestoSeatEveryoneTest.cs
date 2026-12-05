using FluentAssertions;
using LeetCodePractice.Easy;
using Xunit;

namespace LeetCodePractice.Tests;

public class Problem2037_MinimumNumberofMovestoSeatEveryoneTest
{
    [Theory]
    [InlineData(new[] { 3, 1, 5 }, new[] { 2, 7, 4 }, 4)]
    [InlineData(new[] { 4, 1, 5, 9 }, new[] { 1, 3, 2, 6 }, 7)]
    [InlineData(new[] { 2, 2, 6, 6 }, new[] { 1, 3, 2, 6 }, 4)]
    public void TestCases(int[] seats, int[] students, int expected)
    {
        var solution = new Problem2037_MinimumNumberofMovestoSeatEveryone();

        solution.MinMovesToSeat(seats, students).Should().Be(expected);
    }
}
