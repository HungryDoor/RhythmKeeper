using SQLite;
using System.IO;
using System.Linq;
using UnityEngine;

public class DatabaseManager : MonoBehaviour
{

    public PlayerData player;
    public string dbPath;
    public SQLiteConnection dbConnection;

    private static DatabaseManager _instance;

    public static DatabaseManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject obj = new GameObject("DatabaseManager");
                _instance = obj.AddComponent<DatabaseManager>();
                DontDestroyOnLoad(obj);
            }

            return _instance;
        }
    }


    // destroy any non-singleton database managers
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }

        dbPath = Path.Combine(Application.persistentDataPath, "GameData.db");
        dbConnection = new SQLiteConnection(dbPath);
        dbConnection.CreateTable<PlayerData>();
        player = LoadPlayerData(PlayerPrefs.GetString("SaveFile"));
    }

    
    // Returns the player's data of the desired savefile
    public PlayerData LoadPlayerData(string saveFile)
    {
        var player = dbConnection.Table<PlayerData>().Where<PlayerData>(p => p.PlayerName == saveFile).OrderByDescending(p => p.HighScore).FirstOrDefault();
        if (player == null)
        {
            player = new PlayerData
            {
                PlayerName = saveFile,
                HighScore = 0,
                DateArchived = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            dbConnection.Insert(player);
        }
        return player;
    }

    // Saves the data of the player into the database under selected savefile. Saves as new if needed
    public void SavePlayerData(int highScore)
    {
        if (player != null)
        {
            if (highScore > player.HighScore)
            {
                player.HighScore = highScore;
                player.DateArchived = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                dbConnection.Insert(player);
            }
            return;
        }
        else
        {
            player = new PlayerData
            {
                PlayerName = PlayerPrefs.GetString("SaveFile"),
                HighScore = highScore,
                DateArchived = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            dbConnection.Insert(player);
        }
    }

}
