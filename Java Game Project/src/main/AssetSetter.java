package main;

import Enemy.minotaur;
import Enemy.dragon;
import Enemy.goblin;
import Object.*;

public class AssetSetter {
    GamePanel gp;

    public AssetSetter(GamePanel gp){
        this.gp = gp;
    }
    public void setObject(){
        //setez obiectele pentru primul nivel
        gp.obj[0]=new OBJ_TORNADO(gp);
        gp.obj[0].worldX=15*gp.tileSize;
        gp.obj[0].worldY=16*gp.tileSize;

        gp.obj[1]=new OBJ_TORNADO(gp);
        gp.obj[1].worldX=15*gp.tileSize;
        gp.obj[1].worldY=7* gp.tileSize;



    }
    public void setObject1(){
        //setez obiectele pentru al doilea nivel
        gp.obj[0]=new OBJ_TORNADO(gp);
        gp.obj[0].worldX=19*gp.tileSize;
        gp.obj[0].worldY=16*gp.tileSize;

        gp.obj[1]=new OBJ_TORNADO(gp);
        gp.obj[1].worldX=15*gp.tileSize;
        gp.obj[1].worldY=8* gp.tileSize;
    }
    public void setObject2(){
        //setez obiectele pentru al treilea nivel
        gp.obj[0]=new OBJ_TORNADO(gp);
        gp.obj[0].worldX=21*gp.tileSize;
        gp.obj[0].worldY=29
                *gp.tileSize;

        gp.obj[1]=new OBJ_TORNADO(gp);
        gp.obj[1].worldX=15*gp.tileSize;
        gp.obj[1].worldY=7* gp.tileSize;
    }

    public void setEnemy() {
        //setez goblinul
        gp.monster[0] = new goblin(gp);
        gp.monster[0].worldX=15*gp.tileSize;
        gp.monster[0].worldY=4* gp.tileSize;



    }
    public void setEnemy2(){
        //setez dragonul
        gp.monster[0] = new dragon(gp);
        gp.monster[0].worldX=12*gp.tileSize;
        gp.monster[0].worldY=4* gp.tileSize;
    }
    public void setEnemy3(){
        //setez minotaurul
        gp.monster[0] = new minotaur(gp);
        gp.monster[0].worldX=15*gp.tileSize;
        gp.monster[0].worldY=4* gp.tileSize;
    }
}
