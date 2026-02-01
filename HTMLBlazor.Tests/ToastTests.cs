using Bunit;
using HTMLBlazor.Components.Pages;
using Xunit;

namespace HTMLBlazor.Tests;

public class ToastTests : TestContext
{
    [Fact]
    public void Toast_RendersPageTitle()
    {
        // Act
        var cut = RenderComponent<Toast>();

        // Assert
        var heading = cut.Find("h1");
        Assert.Equal("Toast", heading.TextContent);
    }

    [Fact]
    public void Toast_RendersAllButtons()
    {
        // Act
        var cut = RenderComponent<Toast>();

        // Assert
        var buttons = cut.FindAll(".toast-controls button");
        Assert.Equal(4, buttons.Count);
    }

    [Fact]
    public void Toast_InitiallyNoToastsVisible()
    {
        // Act
        var cut = RenderComponent<Toast>();

        // Assert
        var toasts = cut.FindAll(".toast");
        Assert.Empty(toasts);
    }

    [Fact]
    public void Toast_ContainerHasAriaAttributes()
    {
        // Act
        var cut = RenderComponent<Toast>();

        // Assert
        var container = cut.Find(".toast-container");
        Assert.Equal("region", container.GetAttribute("role"));
        Assert.Equal("Notifications", container.GetAttribute("aria-label"));
        Assert.Equal("polite", container.GetAttribute("aria-live"));
    }

    [Fact]
    public void Toast_ShowsSuccessToastWhenButtonClicked()
    {
        // Arrange
        var cut = RenderComponent<Toast>();
        var successButton = cut.Find(".btn-success");

        // Act
        successButton.Click();

        // Assert
        var toast = cut.Find(".toast-success");
        Assert.NotNull(toast);
        Assert.Equal("alert", toast.GetAttribute("role"));
    }

    [Fact]
    public void Toast_ShowsErrorToastWhenButtonClicked()
    {
        // Arrange
        var cut = RenderComponent<Toast>();
        var errorButton = cut.Find(".btn-danger");

        // Act
        errorButton.Click();

        // Assert
        var toast = cut.Find(".toast-error");
        Assert.NotNull(toast);
        Assert.Equal("assertive", toast.GetAttribute("aria-live"));
    }

    [Fact]
    public void Toast_DismissesWhenCloseButtonClicked()
    {
        // Arrange
        var cut = RenderComponent<Toast>();
        var successButton = cut.Find(".btn-success");
        successButton.Click();

        // Act
        var closeButton = cut.Find(".toast-close");
        closeButton.Click();

        // Assert
        var toasts = cut.FindAll(".toast");
        Assert.Empty(toasts);
    }

    [Fact]
    public void Toast_CloseButtonHasAriaLabel()
    {
        // Arrange
        var cut = RenderComponent<Toast>();
        var successButton = cut.Find(".btn-success");

        // Act
        successButton.Click();

        // Assert
        var closeButton = cut.Find(".toast-close");
        Assert.Equal("Close notification", closeButton.GetAttribute("aria-label"));
    }

    [Fact]
    public void Toast_CanShowMultipleToasts()
    {
        // Arrange
        var cut = RenderComponent<Toast>();

        // Act
        cut.Find(".btn-success").Click();
        cut.Find(".btn-danger").Click();
        cut.Find(".btn-warning").Click();

        // Assert
        var toasts = cut.FindAll(".toast");
        Assert.Equal(3, toasts.Count);
    }

    [Fact]
    public void Toast_DisplaysCorrectMessage()
    {
        // Arrange
        var cut = RenderComponent<Toast>();

        // Act
        cut.Find(".btn-success").Click();

        // Assert
        var toastBody = cut.Find(".toast-body");
        Assert.Equal("Operation completed successfully!", toastBody.TextContent);
    }
}
