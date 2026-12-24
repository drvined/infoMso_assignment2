using ProgrammingLearningApp.Domain;
using ProgrammingLearningApp.Execution;
using Xunit;

namespace ProgrammingLearningApp.Tests;

public class ProgramExecutorTests
{
    private static ExecutionResult Run(string text) =>
        new ProgramExecutor().Execute(TestPrograms.Parse(text));

    [Fact]
    public void Example1_TraceAndEndState()
    {
        ExecutionResult result = Run(TestPrograms.Example1);

        Assert.Equal(
            "Move 10, Turn right, Move 10, Turn right, Move 10, Turn right, Move 10, Turn right.",
            result.FormatTrace());
        Assert.Equal("End state (0,0) facing east.", result.FormatEndState());
    }

    [Fact]
    public void Example2_GivesSameResultAsExample1()
    {
        ExecutionResult result = Run(TestPrograms.Example2);

        Assert.Equal(
            "Move 10, Turn right, Move 10, Turn right, Move 10, Turn right, Move 10, Turn right.",
            result.FormatTrace());
        Assert.Equal("End state (0,0) facing east.", result.FormatEndState());
    }

    [Fact]
    public void Example3_EndsAtExpectedPosition()
    {
        ExecutionResult result = Run(TestPrograms.Example3);

        Assert.Equal(3, result.FinalX);
        Assert.Equal(10, result.FinalY);
        Assert.Equal(Direction.South, result.FinalDirection);
    }

    [Fact]
    public void Move_East_IncreasesX()
    {
        ExecutionResult result = Run("Move 4");

        Assert.Equal(4, result.FinalX);
        Assert.Equal(0, result.FinalY);
    }

    [Fact]
    public void MoveZero_LeavesCharacterInPlace()
    {
        ExecutionResult result = Run("Move 0");

        Assert.Equal("Move 0.", result.FormatTrace());
        Assert.Equal(0, result.FinalX);
        Assert.Equal(0, result.FinalY);
    }

    //a repeat with only turns never moves, so the rounds of the repeat itself have to be counted
    [Theory]
    [InlineData("Repeat 2000000000 times\n    Turn left")]
    [InlineData("Repeat 2000000000 times\n    Repeat 0 times\n        Move 1")]
    public void HugeRepeatWithoutMoves_StopsAtTheStepLimit(string text)
    {
        Assert.Throws<ExecutionLimitException>(() => Run(text));
    }

    [Fact]
    public void TurnLeftFromEast_FacesNorth()
    {
        ExecutionResult result = Run("Turn left");

        Assert.Equal(Direction.North, result.FinalDirection);
    }

    [Fact]
    public void Move_PathContainsStartAndEveryStep()
    {
        ExecutionResult result = Run("Move 3");

        Assert.Equal(
            new Position[] { new(0, 0), new(1, 0), new(2, 0), new(3, 0) },
            result.Path);
    }

    [Fact]
    public void Turn_DoesNotAddToPath()
    {
        ExecutionResult result = Run("Turn right");

        Assert.Equal(new Position[] { new(0, 0) }, result.Path);
    }

    [Fact]
    public void MoveTurnMove_PathFollowsTheTurn()
    {
        ExecutionResult result = Run("Move 1\nTurn right\nMove 2");

        Assert.Equal(
            new Position[] { new(0, 0), new(1, 0), new(1, 1), new(1, 2) },
            result.Path);
    }
}
