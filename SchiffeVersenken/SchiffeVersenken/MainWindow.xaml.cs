using NetworkLib;
using SchiffeVersenken.Models;
using System.Net.Sockets;
using System.Windows;

namespace SchiffeVersenken;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window, Receiver 
{
    public static Transfer client;
    public GameModel gameModel = new GameModel();
    public MainWindow()
    {
        InitializeComponent();
        DataContext = gameModel;
        client = new Transfer(new TcpClient("localhost", 12345), this);
        client.Start();
    }

    public void AddDebugInfo(Transfer t, string m, bool sent)
    {
        return;
    }

    public void ReceiveMessage(MSG m, Transfer t)
    {
        if(m.type == MSG.Type.Zug)
        {
            if(gameModel.OwnFields.Where(x => x.Column == m.x && x.Row == m.y)
                .First().State == FieldState.OwnShip)
            {
                gameModel.RemainingTiles--;
                if (gameModel.RemainingTiles == 0)
                {
                    client.Send(new MSG { type = MSG.Type.Antwort, x = m.x, y = m.y, hit = true, youWin = true });
                    gameModel.Phase = GamePhase.Lost;
                    return;
                }
                else
                {
                    client.Send(new MSG { type = MSG.Type.Antwort, x = m.x, y = m.y, hit = true });
                }
            }
            else
            {
                client.Send(new MSG { type = MSG.Type.Antwort, x = m.x, y = m.y, hit = false });
            }
            gameModel.Phase = GamePhase.Playing;
        }
        else if (m.type == MSG.Type.Antwort)
        {
            if(m.hit != null)
            {
                if((bool)m.hit)
                {
                    gameModel.EnemyFields.Where<FieldModel>(x => x.Column == m.x && x.Row == m.y)
                        .First().State = FieldState.Hit;
                }
                else
                {
                    
                    gameModel.EnemyFields.Where<FieldModel>(x => x.Column == m.x && x.Row == m.y)
                        .First().State = FieldState.Miss;
                }
            }
            gameModel.Phase = GamePhase.Waiting;
            if(m.youWin)
            {
                gameModel.Phase = GamePhase.Won;
                return;
            }
        }
        else if (m.type == MSG.Type.AlleDa)
        {
            gameModel.Phase = GamePhase.Placement;
        }
        else if (m.type == MSG.Type.Spielerwahl)
        {
            if(m.duBistStart)
            {
                gameModel.Phase = GamePhase.Playing;
            }
            else
            {
                gameModel.Phase = GamePhase.Waiting;
            }
        }


    }

    public void TransferDisconnected(Transfer t)
    {
        return;
    }

    private void EigenesFeld_PlacementFinished(object sender, EventArgs e)
    {
        gameModel.Phase = GamePhase.Ready;
        client.Send(new MSG { type = MSG.Type.Bereit });
    }
}