package graphics;

import main.ExceptionClass;

import java.awt.image.BufferedImage;

public class Assets  {
    //imagini pentru personaj
    public static BufferedImage up1;
    public static BufferedImage up2;
    public static BufferedImage up3;
    public static BufferedImage down1;
    public static BufferedImage down2;
    public static BufferedImage down3;
    public static BufferedImage right1;
    public static BufferedImage right2;
    public static BufferedImage right3;
    public static BufferedImage left1;
    public static BufferedImage left2;
    public static BufferedImage left3;
    //imagini pentru personaj in stare de atac
    public static BufferedImage attackUp1;
    public static BufferedImage attackUp2;
    public static BufferedImage attackUp3;
    public static BufferedImage attackDown1;
    public static BufferedImage attackDown2;
    public static BufferedImage attackDown3;
    public static BufferedImage attackRight1;
    public static BufferedImage attackRight2;
    public static BufferedImage attackRight3;
    public static BufferedImage attackLeft1;
    public static BufferedImage attackLeft2;
    public static BufferedImage attackLeft3;
    //imagini pentru dale
    public static BufferedImage soil;
    public static BufferedImage grass;
    public static BufferedImage path;
    public static BufferedImage house1;
    public static BufferedImage house2;
    public static BufferedImage house3;
    public static BufferedImage house4;
    public static BufferedImage portal1;
    public static BufferedImage portal2;
    public static BufferedImage portal3;
    public static BufferedImage portal4;
    public static BufferedImage portal5;
    public static BufferedImage portal6;
    public static BufferedImage tree1;
    public static BufferedImage tornado;
    public static BufferedImage tree;
    public static BufferedImage bush;
    public static BufferedImage rock;
    public static BufferedImage gard;
    public static BufferedImage gard1;
    public static BufferedImage bridge1;
    public static BufferedImage bridge2;
    public static BufferedImage bridge3;
    public static BufferedImage bridge4;
    public static BufferedImage water;
    //imagini pentru primul inamic
    public static BufferedImage enemyUp1;
    public static BufferedImage enemyUp2;
    public static BufferedImage enemyUp3;
    public static BufferedImage enemyDown1;
    public static BufferedImage enemyDown2;
    public static BufferedImage enemyDown3;
    public static BufferedImage enemyLeft1;
    public static BufferedImage enemyLeft2;
    public static BufferedImage enemyLeft3;
    public static BufferedImage enemyRight1;
    public static BufferedImage enemyRight2;
    public static BufferedImage enemyRight3;
    //amagini pentru al doilea inamic
    public static BufferedImage enemy1Up1;
    public static BufferedImage enemy1Up2;
    public static BufferedImage enemy1Up3;
    public static BufferedImage enemy1Down1;
    public static BufferedImage enemy1Down2;
    public static BufferedImage enemy1Down3;
    public static BufferedImage enemy1Left1;
    public static BufferedImage enemy1Left2;
    public static BufferedImage enemy1Left3;
    public static BufferedImage enemy1Right1;
    public static BufferedImage enemy1Right2;
    public static BufferedImage enemy1Right3;
    //imagini pentru al treilea inamic
    public static BufferedImage enemy2Up1;
    public static BufferedImage enemy2Up2;
    public static BufferedImage enemy2Up3;
    public static BufferedImage enemy2Down1;
    public static BufferedImage enemy2Down2;
    public static BufferedImage enemy2Down3;
    public static BufferedImage enemy2Left1;
    public static BufferedImage enemy2Left2;
    public static BufferedImage enemy2Left3;
    public static BufferedImage enemy2Right1;
    public static BufferedImage enemy2Right2;
    public static BufferedImage enemy2Right3;
    //imagini pentru inimi
    public static BufferedImage full;
    public static BufferedImage half;
    public static BufferedImage empty;



    public Assets() throws ExceptionClass {
        Init();
    }
    public static void Init(){
        SpriteSheets sheet = new SpriteSheets(ImageLoader.LoadImage("/player/attackSprite.png"));
        up1=sheet.crop(0,0);
        up2=sheet.crop(1,0);
        up3=sheet.crop(2,0);
        down1=sheet.crop(0,2);
        down2=sheet.crop(1,2);
        down3=sheet.crop(2,2);
        right1=sheet.crop(0,3);
        right2=sheet.crop(1,3);
        right3=sheet.crop(2,3);
        left1=sheet.crop(0,1);
        left2=sheet.crop(1,1);
        left3=sheet.crop(2,1);
        attackUp1=sheet.crop(1,16);
        attackUp2=sheet.crop(2,16);
        attackUp3=sheet.crop(3,16);
        attackDown1=sheet.crop(1,18);
        attackDown2=sheet.crop(2,18);
        attackDown3=sheet.crop(3,18);
        attackRight1=sheet.crop(1,19);
        attackRight2=sheet.crop(2,19);
        attackRight3=sheet.crop(3,19);
        attackLeft1=sheet.crop(1,17);
        attackLeft2=sheet.crop(2,17);
        attackLeft3=sheet.crop(3,17);
        SpriteSheets sheet1=new SpriteSheets(ImageLoader.LoadImage("/textures/Sprites.png"));
        soil=sheet1.crop1(2,4);
        grass=sheet1.crop1(2,2);
        path=sheet1.crop1(2,3);
        house1=sheet1.crop1(3,0);
        house2=sheet1.crop1(3,1);
        house3=sheet1.crop1(3,2);
        house4=sheet1.crop1(0,3);
        bridge1=sheet1.crop1(0,0);
        bridge2=sheet1.crop1(1,0);
        bridge3=sheet1.crop1(0,1);
        bridge4=sheet1.crop1(1,1);
        portal1=sheet1.crop1(3,3);
        portal2=sheet1.crop1(4,0);
        portal3=sheet1.crop1(4,1);
        portal4=sheet1.crop1(4,2);
        portal5=sheet1.crop1(4,3);
        portal6=sheet1.crop1(0,4);
        tornado=sheet1.crop1(3,4);
        tree=sheet1.crop1(1,3);
        rock=sheet1.crop1(1,4);
        gard=sheet1.crop1(1,2);
        gard1=sheet1.crop1(0,2);
        bush=sheet1.crop1(2,0);
        tree1=sheet1.crop1(2,1);
        water=sheet1.crop1(4,4);
        SpriteSheets sheet2 = new SpriteSheets(ImageLoader.LoadImage("/Enemy/goblin.png"));
        enemyUp1 = sheet2.crop3(8,2);
        enemyUp2 = sheet2.crop3(9,2);
        enemyUp3 = sheet2.crop3(10, 2);
        enemyDown1 = sheet2.crop3(8, 0);
        enemyDown2 = sheet2.crop3(9, 0);
        enemyDown3 = sheet2.crop3(10, 0);
        enemyLeft1 = sheet2.crop3(8, 3);
        enemyLeft2 = sheet2.crop3(9, 3);
        enemyLeft3 = sheet2.crop3(10, 3);
        enemyRight1 = sheet2.crop3(8, 1);
        enemyRight2 = sheet2.crop3(9, 1);
        enemyRight3 = sheet2.crop3(10, 1);
        SpriteSheets sheet3 = new SpriteSheets(ImageLoader.LoadImage("/Objects/hearts.png"));
        full = sheet3.crop2(1,0);
        empty = sheet3.crop2(0,0);
        half = sheet3.crop2(2,0);
        SpriteSheets sheet4 = new SpriteSheets(ImageLoader.LoadImage("/Enemy/dragon.png"));
        enemy1Up1 = sheet4.crop(0,15);
        enemy1Up2 = sheet4.crop(1,15);
        enemy1Up3 = sheet4.crop(2, 15);
        enemy1Down1 = sheet4.crop(0, 13);
        enemy1Down2 = sheet4.crop(1, 13);
        enemy1Down3 = sheet4.crop(2, 13);
        enemy1Left1 = sheet4.crop(0, 16);
        enemy1Left2 = sheet4.crop(1, 16);
        enemy1Left3 = sheet4.crop(2, 16);
        enemy1Right1 = sheet4.crop(0, 14);
        enemy1Right2 = sheet4.crop(1, 14);
        enemy1Right3 = sheet4.crop(2, 14);

        SpriteSheets sheet5 = new SpriteSheets(ImageLoader.LoadImage("/Enemy/minotaur.png"));
        enemy2Up1 = sheet5.crop(0,10);
        enemy2Up2 = sheet5.crop(1,10);
        enemy2Up3 = sheet5.crop(2, 10);
        enemy2Down1 = sheet5.crop(0, 8);
        enemy2Down2 = sheet5.crop(1, 8);
        enemy2Down3 = sheet5.crop(2, 8);
        enemy2Left1 = sheet5.crop(0, 11);
        enemy2Left2 = sheet5.crop(1, 11);
        enemy2Left3 = sheet5.crop(2, 11);
        enemy2Right1 = sheet5.crop(0, 9);
        enemy2Right2 = sheet5.crop(1, 9);
        enemy2Right3 = sheet5.crop(2, 9);
    }

}
