using Mixdeck.App.Localization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace Mixdeck.App.ViewModels.Shared;

/// <summary>Fonctions x:Bind qui renvoient des objets d'interface (pinceaux).</summary>
public static class ShellConverters
{
    public static Brush ConnectionBrush(bool connected) =>
        (Brush)Application.Current.Resources[connected ? "SystemFillColorSuccessBrush" : "SystemFillColorCautionBrush"];

    /// <summary>Vrai avec --demo : l'état de connexion dit alors que le moteur est simulé.</summary>
    public static bool IsDemo { get; set; }

    public static string ConnectionShort(bool connected) =>
        connected ? Strings.Get(IsDemo ? "CS_078_Demo" : "CS_078") : Strings.Get("CS_079");
}
