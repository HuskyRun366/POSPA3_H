namespace SchiffeVersenkenClient.Network
{
    /// <summary>
    /// Interface fuer alle Klassen die Nachrichten vom Transfer empfangen wollen.
    /// Wird vom GameModeView implementiert.
    /// </summary>
    public interface Receiver
    {
        // Wird aufgerufen wenn eine vollstaendige XML-Nachricht empfangen wurde
        void ReceiveMessage(MSG m, Transfer t);

        // Wird aufgerufen wenn die Verbindung getrennt wurde
        void TransferDisconnected(Transfer t);

        // Debug-Ausgabe fuer gesendete/empfangene Nachrichten
        void AddDebugInfo(Transfer t, string m, bool sent);
    }
}
