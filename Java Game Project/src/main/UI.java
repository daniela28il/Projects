package main;

import entity.Entity;
import Object.OBJ_HEART;
import graphics.ImageLoader;
import javax.imageio.ImageIO;
import java.awt.*;
import java.awt.image.BufferedImage;
import java.io.IOException;
public class UI {

    GamePanel gp;
    Graphics2D g2;
    Font arial_40;
    public int commandNum = 0;
    BufferedImage heart_full, heart_half, heart_empty;
    int subState = 0;
    public UI(GamePanel gp){

        this.gp = gp;
        arial_40 = new Font("Arial", Font.PLAIN, 40);

        Entity heart = new OBJ_HEART(gp);
        heart_full = heart.image;
        heart_empty = heart.image1;
        heart_half = heart.image2;
    }
    public void draw(Graphics2D g2) throws IOException {
        this.g2 = g2;
        g2.setFont(arial_40);
        g2.setColor(Color.WHITE);

        //title state
        if(gp.gameState == gp.titleState){
            drawTitleScreen();
        }

        if(gp.gameState == gp.rulesState)
        {
            drawRules();
        }

        if(gp.gameState == gp.playState){
            drawPlayerLife();
        }
        if(gp.gameState == gp.pauseState){
            drawPlayerLife();
            drawPauseScreen();
        }
        //game menu
        if(gp.gameState == gp.optionsState){
            drawOptionScreen();
        }
        if(gp.gameState == gp.gameOverState){
            gameOverScreen();
        }
        if(gp.YouWonState){
            youWonScreen();
        }
    }

    public void drawPlayerLife(){
        int x = gp.tileSize/2;
        int y = gp.tileSize/2;
        int i = 0;
        //draw black heart
        while(i<gp.player.maxLife/2){
            g2.drawImage(heart_empty, x,y, null);
            i++;
            x += gp.tileSize;
        }
        //reset
        x = gp.tileSize/2;
        y = gp.tileSize/2;
        i = 0;
        //draw current life
        while(i<gp.player.life){
            g2.drawImage(heart_half, x, y, null);
            i++;
            if(i<gp.player.life){
                g2.drawImage(heart_full, x, y, null);
            }
            i++;
            x += gp.tileSize;
        }
    }
    public void drawTitleScreen() throws IOException {
        //title name

        g2.drawImage(ImageIO.read(ImageLoader.class.getResource("/Images/title.png")), 0, 0, gp.width, gp.height, null);
        g2.setFont(g2.getFont().deriveFont(Font.BOLD,96F));
        String text = "THE WAY HOME";
        int x = getXforCenter(text);
        int y = gp.tile_size * 10;

        //shadow
        g2.setColor(Color.BLACK);
        g2.drawString(text, x+5, y+5);
        Color c = new Color(224,255,255);
        g2.setColor(c);
        g2.drawString(text, x, y);

        //menu
        g2.setFont(g2.getFont().deriveFont(Font.BOLD,48F));
        text = "NEW GAME";
        x = getXforCenter(text);
        y += gp.tile_size * 12;
        g2.drawString(text, x, y);
        if(commandNum == 0){
            g2.drawString(">", x-gp.tileSize, y);
        }
        text = "RULES";
        x = getXforCenter(text);
        y += gp.tile_size*4;
        g2.drawString(text, x, y);
        if(commandNum == 1){
            g2.drawString(">", x-gp.tileSize, y);
        }
        text = "EXIT";
        x = getXforCenter(text);
        y += gp.tile_size*4;
        g2.drawString(text, x, y);
        if(commandNum == 2){
            g2.drawString(">", x-gp.tileSize, y);
        }
    }

    public void youWonScreen() throws IOException {
        //load image
        g2.drawImage(ImageIO.read(ImageLoader.class.getResource("/Images/wonScreen.png")), 0, 0, gp.width, gp.height, null);
        g2.setFont(g2.getFont().deriveFont(Font.BOLD,96F));
        //you won text
        String text = "YOU WON";
        int x = getXforCenter(text);
        int y = gp.tile_size * 20;
        g2.drawString(text,x,y);
        //shadow
        g2.setColor(Color.BLACK);
        g2.drawString(text, x+5, y+5);
        Color c = new Color(224,255,255);
        g2.setColor(c);
        g2.drawString(text, x, y);
        //score
        g2.setFont(g2.getFont().deriveFont(Font.ITALIC,45F));
        text = "SCORE: ";
        x = getXforCenter(text)-20;
        y +=100;
        g2.drawString(text + gp.levelScore,x,y);
    }
    public void drawRules(){
        g2.setColor(Color.BLACK);
        g2.fillRect(0,0,gp.width, gp.height);
        g2.setColor(Color.WHITE);
        g2.setFont(g2.getFont().deriveFont(Font.BOLD,50F));
        String text = "Rules";
        int x = getXforCenter(text);
        int y = gp.tile_size * 10;
        g2.drawString(text, x, y);
        g2.setFont(g2.getFont().deriveFont(Font.ITALIC,18F ));
        text = "Jocul are ca scop iesirea din taramul magic. Se dau lupte intre protagonist si diverse creaturi";
        x = getXforCenter(text); y += 25; g2.drawString(text, x, y);
        text = "iar acestia se lupta pana cand viata unuia dintre ei se scurge, dacă câștiga protagonistul se ";
        x = getXforCenter(text); y += 25; g2.drawString(text, x, y);
        text = "deschide portalul spre o alta locație, în caz contrar se reia nivelul.";
        x = getXforCenter(text); y += 25; g2.drawString(text, x, y);
        text = "Personajul se mișcă pe tabla de joc cu ajutorul tastaturii. Astfel, folosite în acest joc sunt:";
        x = getXforCenter(text); y += 25; g2.drawString(text, x, y);
        text = " “UP’, care îi permite personajului să se miște înainte;";
        x = getXforCenter(text); y += 25; g2.drawString(text, x, y);
        text = " “DOWN”, cu care se poate deplasa înapoi;";
        x = getXforCenter(text); y += 25; g2.drawString(text, x, y);
        text = " “LEFT”,  care îi permite să se miște la stânga;";
        x = getXforCenter(text); y += 25; g2.drawString(text, x, y);
        text = " “RIGHT”, cu care se deplasează la dreapta;";
        x = getXforCenter(text); y += 25; g2.drawString(text, x, y);
        text = " “ESC”, cu care se acceseaza meniul de optiuni;";
        x = getXforCenter(text); y += 25; g2.drawString(text, x, y);
        text = " “BACKSPACE”, cu care se puune pe pauza.";
        x = getXforCenter(text); y += 25; g2.drawString(text, x, y);
    }
    public void drawPauseScreen(){
        String text = "PAUSE";
        int x = getXforCenter(text);

        int y = gp.height/2;

        g2.drawString(text, x, y);
    }

    public int getXforCenter(String text){
        int l = (int)g2.getFontMetrics().getStringBounds(text,g2).getWidth();
        return gp.width/2 - l/2;
    }

    public void drawOptionScreen(){
        g2.setColor(Color.GRAY);
        g2.setFont(g2.getFont().deriveFont(32F));
        int frameX = gp.tile_size * 6;
        int frameY = gp.tile_size;
        int frameWidth = gp.tile_size * 12;
        int frameHeight = gp.tile_size * 16;
        drawSubWindow(frameX, frameY, frameWidth, frameHeight);

        switch(subState){
            case 0: options_top();break;
            case 1:
            case 2:
                break;
        }

    }
    public void options_top(){
        int textX;
        int textY = 0;
        g2.setColor(Color.BLACK);
        //title
        String text = "Options";
        textX = gp.tile_size + 120;
        textY +=  gp.tileSize ;
        g2.drawString(text, textX, textY);
        //menu
        textX =  gp.tileSize +80;
        textY += gp.tile_size*4;
        g2.drawString("Reset", textX, textY);
        if(commandNum == 0){
            g2.drawString(">", textX-20, textY);
        }
        textX = gp.tileSize+80;
        textY += gp.tile_size*3;
        g2.drawString("Back", textX, textY);
        if(commandNum == 1){
            g2.drawString(">", textX-20, textY);
        }
        textX = gp.tileSize+80;
        textY += gp.tile_size*3;
        g2.drawString("Exit", textX, textY);
        if(commandNum == 2){
            g2.drawString(">", textX-20, textY);
        }

    }
    public void drawSubWindow(int x, int y, int width, int height){
        Color c = new Color(0,0,0,210);
        g2.setColor(c);
        g2.fillRoundRect(x,y,width, height, 35,35);

        c = new Color(255,255,255);
        g2.setColor(c);
        g2.setStroke(new BasicStroke(5));
        g2.fillRoundRect(x+5,y+5,width-10, height-10, 25,25);
    }
    public void gameOverScreen(){
        g2.setColor(new Color(0,0,0,150));
        g2.fillRect(0,0,gp.width, gp.height);
        int x;
        int y;
        String text;
        g2.setFont(g2.getFont().deriveFont(Font.BOLD, 110f));
        text = "GAME OVER";
        //shadow
        g2.setColor(Color.BLACK);
        x = getXforCenter(text);
        y = gp.tileSize * 4;
        g2.drawString(text, x, y);
        //text
        g2.setColor(Color.WHITE);
        g2.drawString(text, x-4, y-4);

        //retry
        g2.setFont(g2.getFont().deriveFont(Font.ITALIC,50f));
        text = "Retry";
        x= getXforCenter(text);
        y += gp.tileSize * 4;
        g2.drawString(text, x, y);
        if( commandNum == 0){
            g2.drawString(">", x-40, y);
        }
        //to the title screen
        text = "Exit";
        x= getXforCenter(text);
        y += 55;
        g2.drawString(text, x, y);
        if( commandNum == 1){
            g2.drawString(">", x-40, y);
        }
    }
}
