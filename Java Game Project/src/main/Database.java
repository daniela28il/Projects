package main;
import java.sql.*;
public class Database {
    static Connection c = null;
    static Statement stmt = null;
    static GamePanel gp;
    public Database(GamePanel gp){
        Database.gp = gp;
    }
    static void CreateTable(Statement stmt) throws SQLException{
        String sql = "CREATE TABLE IF NOT EXISTS PAOO" +
                "(LEVEL INT NOT NULL, " +
                "POS_X INT NOT NULL, "+
                "POS_Y INT NOT NULL, "+
                "GAME_STATE INT NOT NULL, " +
                "SCORE INT NOT NULL, " +
                "ENEMY STRING NOT NULL)";
        stmt.execute(sql);
        stmt.close();
    }

    static void Insert(){
        try{
            stmt.executeUpdate("DELETE FROM PAOO");
            stmt.executeUpdate("INSERT INTO PAOO " +
                    "VALUES (1 ," + gp.player.getPositionX() +","+ gp.player.getPositionY() +"," + gp.gameState +","+gp.levelScore+", 'Goblin' );");
            stmt.executeUpdate("INSERT INTO PAOO " +
                    "VALUES (2 ," + gp.player.getPositionX() +","+ gp.player.getPositionY() +"," + gp.gameState +","+gp.levelScore+", 'Dragon' );");
            stmt.executeUpdate("INSERT INTO PAOO " +
                    "VALUES (3 ," + gp.player.getPositionX() +","+ gp.player.getPositionY() +"," + gp.gameState +","+gp.levelScore+", 'Minotaur' );");

        }catch(SQLException e)
        {
            e.printStackTrace();
        }
    }

    public static void connect(){
        try{
            Class.forName("org.sqlite.JDBC");
            c = DriverManager.getConnection("jdbc:sqlite:jocPAOO.db");
            stmt = c.createStatement();
            CreateTable(stmt);
            Insert();

        } catch (Exception e) {
            System.err.println( e.getClass().getName() + ": " + e.getMessage() );
            System.exit(0);
        }
        System.out.println("Opened database successfully");
    }
}
