package main;

import entity.Entity;
import entity.Player;
import graphics.Assets;
import tile.TileManager;

import javax.swing.*;
import java.awt.*;
import java.io.IOException;
import java.util.ArrayList;
import java.util.Comparator;

import static main.Database.Insert;

public class GamePanel extends JPanel implements Runnable{
    //screen settings
    public int tile_size=16;
    public int scale=3;
    public final int tileSize=tile_size*scale;
    public final int maxCol = 16;
    public final int maxRow = 12;
    public final int width = tileSize*maxCol;
    public final int height = tileSize*maxRow;

    //world map settings
    public final int maxWorldCol=30;
    public final int maxWorldRow=50;
    public final int titleState=0;
    public final int worldWidth=tileSize*maxWorldCol;
    public final int worldHeight=tileSize*maxWorldRow;

    int FPS=60;

    public KeyHandler key=new KeyHandler(this);
    Thread gameThread;
    public Player player=new Player(this,key);
    public CollisionChecker cChecker=new CollisionChecker(this);

    public AssetSetter aSetter = new AssetSetter(this);
    public Assets assets=new Assets();
    public TileManager tileM=new TileManager(this);
    public Entity[] obj =new Entity[5];

    public Entity[] monster = new Entity[2];
    ArrayList<Entity> entityList = new ArrayList<>();
    public UI ui = new UI(this);
    public int gameState;
    public final int playState = 1;
    public final int pauseState = 2;
    public final int optionsState = 3;
    public final int gameOverState = 6;
    public final int rulesState = 4;
    public boolean YouWonState = false;
    public int levelScore = 0;
    public int currentLevel;


    public GamePanel() throws ExceptionClass {
        this.setPreferredSize(new Dimension(width,height));
        this.setBackground(Color.black);
        this.setDoubleBuffered(true);
        this.addKeyListener(key);
        this.setFocusable(true);
    }

    public void setUpGame(){
        aSetter.setObject();
        aSetter.setEnemy();
        gameState = titleState;
        Database db = new Database(this);
        Database.connect();

    }
    public void retry(){
        player.Restart(0);
        player.restoreLife();
        levelScore = 0;
    }
    public void restart(){
        player.setValues();
        player.restoreLife();
    }
    public void StartGame(){
        gameThread=new Thread(this);
        gameThread.start();
    }

    public void run() {
        double drawInterval=1000000000/FPS;
        double delta=0;
        long lastTime=System.nanoTime();
        long currentTime;
        long timer=0;
        int drawCount=0;

        while(gameThread !=null) {
            currentTime=System.nanoTime();
            delta+=(currentTime-lastTime)/drawInterval;
            timer +=(currentTime-lastTime);
            lastTime=currentTime;
            if(delta>=1){
                try {
                    update();
                } catch (IOException | ExceptionClass e) {
                    throw new RuntimeException(e);
                }
                repaint();
                delta--;
                drawCount++;
            }
            if(timer>=1000000000){
                drawCount=0;
                timer=0;
            }

        }
    }
    public void update() throws IOException, ExceptionClass {
        if(gameState == playState){
            player.update();
            for(int i = 0;i<monster.length;i++) {
                if (monster[i] != null) {
                    if (monster[i].alive && !monster[i].dying) {
                        monster[i].update();
                    }
                    if (!monster[i].alive) {
                        monster[i] = null;
                        levelScore += Entity.score;
                        System.out.println(levelScore);
                    }
                }

            }
            Insert();
        }
        if(gameState == pauseState){
            //TODO
        }

    }
    public void paintComponent(Graphics g){
        super.paintComponent(g);
        Graphics2D g2=(Graphics2D) g;

        //title screen
        if(gameState == titleState){
            try {
                ui.draw(g2);
            } catch (IOException e) {
                throw new RuntimeException(e);
            }
        }
        else{
            tileM.draw(g2);
            entityList.add(player);
            for (Entity entity : obj) {
                if (entity != null) {
                    entityList.add(entity);
                }
            }
            for (Entity entity : monster) {
                if (entity != null) {
                    entityList.add(entity);
                }
            }
            entityList.sort(Comparator.comparingInt(o -> o.worldY));

            for (Entity entity : entityList) {
                entity.draw(g2);
            }
            entityList.clear();

            try {
                ui.draw(g2);
            } catch (IOException e) {
                throw new RuntimeException(e);
            }
            g2.dispose();

        }

    }
}
