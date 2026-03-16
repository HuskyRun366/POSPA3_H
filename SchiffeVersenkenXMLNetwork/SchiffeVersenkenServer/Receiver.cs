namespace SchiffeVersenkenServer
{
    /// <summary>
    /// Interface fuer Klassen die Nachrichten vom Transfer empfangen.
    /// Wird vom Server implementiert.
    /// </summary>
    public interface Receiver
    {
        // Wird aufgerufen wenn eine XML-Nachricht empfangen wurde
        void ReceiveMessage(MSG m, Transfer t);

        // Wird aufgerufen wenn ein Client die Verbindung trennt
        void TransferDisconnected(Transfer t);

        // Debug-Ausgabe
        void AddDebugInfo(Transfer t, string m, bool sent);
    }
}
