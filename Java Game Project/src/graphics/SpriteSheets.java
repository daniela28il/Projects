package graphics;

import java.awt.image.BufferedImage;

public class SpriteSheets {
    private final BufferedImage spriteSheet;              /*!< Referinta catre obiectul BufferedImage ce contine sprite sheet-ul.*/
    private static final int    tileWidth   = 62;   //latimea pt personaj, al doilea enemy, al treilea enemy
    private static final int    tileHeight  = 64;   //lungimea pt personaj, al doilea enemy, al treilea enemy
    private static final int    tileWidth1   = 59;  //latime enemy 1
    private static final int    tileHeight1  = 65;  //lungime enemy 1
    private static final int tileWTiles=48;         //latime dala
    private static final int tileHTiles=48;         //lungime dala
    private static final int heartWidth = 32;
    private static final int heartHeight = 32;
    public SpriteSheets(BufferedImage buffImg)
    {
        spriteSheet = buffImg;
    }
    public BufferedImage crop(int x, int y)
    {
        return spriteSheet.getSubimage(x*tileWidth, y*tileHeight, tileWidth, tileHeight);
    }
    public BufferedImage crop1(int x, int y)
    {
        return spriteSheet.getSubimage(x*tileWTiles, y*tileHTiles, tileWTiles, tileHTiles);
    }
    public BufferedImage crop2(int x, int y)
    {
        return spriteSheet.getSubimage(x*heartWidth, y*heartHeight, heartWidth, heartHeight);
    }
    public BufferedImage crop3(int x, int y)
    {
        return spriteSheet.getSubimage(x*tileWidth1, y*tileHeight1, tileWidth1, tileHeight1);
    }

}
