using Bunit;
using HTMLBlazor.Components.Pages;
using Xunit;

namespace HTMLBlazor.Tests;

public class DialogTests : TestContext
{
    [Fact]
    public void Dialog_RendersPageTitle()
    {
        // Act
        var cut = RenderComponent<Dialog>();

        // Assert
        var heading = cut.Find("h1");
        Assert.Equal("Dialog", heading.TextContent);
    }

    [Fact]
    public void Dialog_RendersOpenButton()
    {
        // Act
        var cut = RenderComponent<Dialog>();

        // Assert
        var button = cut.Find("button.btn-primary");
        Assert.Equal("Open Dialog", button.TextContent);
    }

    [Fact]
    public void Dialog_InitiallyHidden()
    {
        // Act
        var cut = RenderComponent<Dialog>();

        // Assert - dialog overlay should not be present initially
        Assert.Throws<Bunit.ElementNotFoundException>(() => cut.Find(".dialog-overlay"));
    }

    [Fact]
    public void Dialog_ShowsWhenOpenButtonClicked()
    {
        // Arrange
        var cut = RenderComponent<Dialog>();
        var openButton = cut.Find("button.btn-primary");

        // Act
        openButton.Click();

        // Assert
        var dialogContent = cut.Find(".dialog-content p");
        Assert.Equal("this is a dialog", dialogContent.TextContent);
    }

    [Fact]
    public void Dialog_ClosesWhenCloseButtonClicked()
    {
        // Arrange
        var cut = RenderComponent<Dialog>();
        var openButton = cut.Find("button.btn-primary");
        openButton.Click();

        // Act
        var closeButton = cut.Find(".dialog-content button.btn-secondary");
        closeButton.Click();

        // Assert - dialog should be closed
        Assert.Throws<Bunit.ElementNotFoundException>(() => cut.Find(".dialog-overlay"));
    }
}
