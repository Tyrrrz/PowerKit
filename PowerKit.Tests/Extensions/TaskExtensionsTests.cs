using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using AwesomeAssertions;
using PowerKit.Extensions;

namespace PowerKit.Tests.Extensions;

public class TaskExtensionsTests
{
    [Test]
    public async Task DelayUntil_ConditionAlreadyMet_Test()
    {
        // Act
        var task = Task.DelayUntil(() => true);

        // Assert
        task.IsCompletedSuccessfully.Should().BeTrue();
        await task;
    }

    [Test]
    public async Task DelayUntil_DefaultPollInterval_Test()
    {
        // Arrange
        var checks = 0;
        var stopwatch = Stopwatch.StartNew();

        // Act
        await Task.DelayUntil(() => ++checks == 2);

        // Assert
        checks.Should().Be(2);
        stopwatch.Elapsed.Should().BeGreaterThanOrEqualTo(TimeSpan.FromMilliseconds(40));
    }

    [Test]
    public async Task DelayUntil_DefaultPollInterval_ForwardsCancellation_Test()
    {
        // Arrange
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        // Act
        Func<Task> act = () => Task.DelayUntil(() => false, cancellation.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Test]
    public async Task Catch_ReturnsFaultException_Test()
    {
        // Arrange
        var task = Task.Run(() => throw new InvalidOperationException("test error"));

        // Act
        var exception = await task.Catch();

        // Assert
        task.IsFaulted.Should().BeTrue();
        exception.Should().NotBeNull();
        exception!.InnerException.Should().BeOfType<InvalidOperationException>();
    }

    [Test]
    public async Task Catch_SuccessfulTask_ReturnsNull_Test()
    {
        // Arrange
        var task = Task.CompletedTask;

        // Act
        var exception = await task.Catch();

        // Assert
        task.IsCompletedSuccessfully.Should().BeTrue();
        exception.Should().BeNull();
    }

    [Test]
    public async Task Select_NonGenericTask_Test()
    {
        // Arrange
        var task = Task.CompletedTask;

        // Act
        var result = await task.Select(() => 42);

        // Assert
        result.Should().Be(42);
    }

    [Test]
    public async Task Select_NonGenericTask_FaultedTask_PropagatesException_Test()
    {
        // Arrange
        var invoked = false;
        var task = Task.Run(() => throw new InvalidOperationException("test error"));

        // Act
        Func<Task> act = () =>
            task.Select(() =>
            {
                invoked = true;
                return 42;
            });

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
        invoked.Should().BeFalse();
    }

    [Test]
    public async Task Select_GenericTask_Test()
    {
        // Arrange
        var task = Task.FromResult(42);

        // Act
        var result = await task.Select(x => x.ToString());

        // Assert
        result.Should().Be("42");
    }

    [Test]
    public async Task Catch_DoesNotRaiseUnobservedTaskException_Test()
    {
        // Arrange
        var unobservedRaised = false;

        EventHandler<UnobservedTaskExceptionEventArgs> handler = (_, e) =>
        {
            if (e.Exception.InnerException is InvalidOperationException { Message: "test error" })
                unobservedRaised = true;

            e.SetObserved();
        };

        TaskScheduler.UnobservedTaskException += handler;

        try
        {
            // Act
            _ = Task.Run(() => throw new InvalidOperationException("test error")).Catch();

            await Task.Delay(50);

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            // Assert
            unobservedRaised.Should().BeFalse();
        }
        finally
        {
            TaskScheduler.UnobservedTaskException -= handler;
        }
    }
}
