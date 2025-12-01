using SQLite;

[Table("PlayerData")]
public class PlayerData
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string PlayerName { get; set; }
    public int HighScore { get; set; }
    public string DateArchived { get; set; }
}
