namespace VideoGameLibrary.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public int FriendId { get; set; }
        public DateTime LoanDate { get; set; }

        public Game Game { get; set; }
        public Friend Friend { get; set; }
    }

}
