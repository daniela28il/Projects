package tile;
import graphics.Assets;
import main.GamePanel;
import main.UtilityTool;

import java.awt.*;
import java.awt.image.BufferedImage;
import java.io.BufferedReader;
import java.io.InputStream;
import java.io.InputStreamReader;

public class TileManager {
    GamePanel gp;
    //vectorul de imagini
    public Tile[] tile;
    //numarul dalei
    public int[][] mapTileNum;

    public TileManager(GamePanel gp){
        this.gp=gp;
        tile=new Tile[30];
        mapTileNum=new int[gp.maxWorldRow][gp.maxWorldCol];
        getTileImage();
        loadMap("/maps/Map.csv");
    }
    public void getTileImage() {
        //pun in vector imaginea si setez coliziunea dalei cu personajul
        setup(0,Assets.bridge1, false);
        setup(1,Assets.bridge2, false);
        setup(2,Assets.bush, true);
        setup(3,Assets.house1, true);
        setup(4,Assets.portal2, false);
        setup(5,Assets.bridge3, false);
        setup(6,Assets.bridge4, false);
        setup(7,Assets.tree1, true);
        setup(8,Assets.house2, true);
        setup(9,Assets.portal3, false);
        setup(10,Assets.gard1, true);
        setup(11,Assets.gard, true);
        setup(12,Assets.grass, true);
        setup(13,Assets.house3, true);
        setup(14,Assets.portal4, false);
        setup(15,Assets.house4, true);
        setup(16,Assets.tree, true);
        setup(17,Assets.path, false);
        setup(18,Assets.portal1, false);
        setup(19,Assets.portal5, false);
        setup(20,Assets.portal6, false);
        setup(21,Assets.rock, true);
        setup(22,Assets.soil, false);
        setup(23,Assets.tornado, false);
        setup(24,Assets.water, true);

    }

    public void setup(int index, BufferedImage image, boolean collision ){
        UtilityTool uTool = new UtilityTool();
        tile[index] = new Tile();
        tile[index].image = image;
        tile[index].image = uTool.scaledImage(tile[index].image,48, 48);
        tile[index].collision = collision;

    }

    public void loadMap(String filePath){
        //citesc mapa, care este de tip .csv
        try{
            InputStream is=getClass().getResourceAsStream(filePath);
            BufferedReader br=new BufferedReader(new InputStreamReader(is));
            for (int row = 0; row < gp.maxWorldRow; ++row) {
                String line = br.readLine();
                String[] num = line.split(",");
                for (int col = 0; col < gp.maxWorldCol; ++col) {
                    int number = Integer.parseInt(num[col]);
                    mapTileNum[row][col] = number;
                }
            }
            br.close();
        }catch(Exception e){
            System.out.println(e.getMessage());
        }
    }

    public void draw(Graphics2D g2){

        //desenez mapa
        for (int row = 0; row < gp.maxWorldRow; ++row) {
            for (int col = 0; col < gp.maxWorldCol; ++col) {
                int tileNum = mapTileNum[row][col];
                int worldX = col * gp.tileSize;
                int worldY = row * gp.tileSize;
                int screenX = worldX - gp.player.worldX + gp.player.screenX;
                int screenY = worldY - gp.player.worldY + gp.player.screenY;

                //stop moving camera at the edge
                if (gp.player.screenX > gp.player.worldX) {
                    screenX = worldX;
                }
                if (gp.player.screenY > gp.player.worldY) {
                    screenY = worldY;
                }
                int RightOffset = gp.width - gp.player.screenX;
                if (RightOffset > gp.worldWidth - gp.player.worldX) {
                    screenX = gp.width - (gp.worldWidth - worldX);
                }
                int BottomOffset = gp.height - gp.player.screenY;
                if (BottomOffset > gp.worldHeight - gp.player.worldY) {
                    screenY = gp.height - (gp.worldHeight - worldY);
                }

                if (worldX + gp.tileSize > gp.player.worldX - gp.player.screenX &&
                        worldX - gp.tileSize < gp.player.worldX + gp.player.screenX &&
                        worldY + gp.tileSize > gp.player.worldY - gp.player.screenY &&
                        worldY - gp.tileSize < gp.player.worldY + gp.player.screenY) {
                    g2.drawImage(tile[tileNum].image, screenX, screenY, null);
                } else if (gp.player.screenX > gp.player.worldX ||
                        gp.player.screenY > gp.player.worldY ||
                        RightOffset > gp.worldWidth - gp.player.worldX ||
                        BottomOffset > gp.worldHeight - gp.player.worldY) {
                    g2.drawImage(tile[tileNum].image, screenX, screenY, null);
                }
            }
        }

    }

}

