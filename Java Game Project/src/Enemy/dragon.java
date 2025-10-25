package Enemy;

import entity.Entity;
import graphics.Assets;
import main.GamePanel;

import java.util.Random;

public class dragon extends Entity { //cel de-al doilea adversar, o clasa ce extinde Entity

    public dragon(GamePanel gp) {
        super(gp); //constructorul de la Entity
        //dau valori variabilelor din Entity, corespunzatoare acestui monstru
        type = 1;
        name = "Dragon";
        speed = 4;
        maxLife = 8;
        life = maxLife;
        score = 40;
        //valorile patratului care semnifica solidArea, partea cu care interactioneaza
        solidArea.x = 10;
        solidArea.y = 18;
        solidArea.width = 42;
        solidArea.height = 30;
        solidAreaDefaultX = solidArea.x;
        solidAreaDefaultY = solidArea.y;
        //imaginile optinute de pe sprite
        getImage();

    }
    public void getImage(){
        up1 = Assets.enemy1Up1;
        up2 = Assets.enemy1Up2;
        up3 = Assets.enemy1Up3;
        down1 = Assets.enemy1Down1;
        down2 = Assets.enemy1Down2;
        down3 = Assets.enemy1Down3;
        left1 = Assets.enemy1Left1;
        left2 = Assets.enemy1Left2;
        left3 = Assets.enemy1Left3;
        right1 = Assets.enemy1Right1;
        right2 = Assets.enemy1Right2;
        right3 = Assets.enemy1Right3;
    }
    public void setAction(){
        actionLockCounter ++;
        if(actionLockCounter == 100){
            Random random = new Random();
            int i = random.nextInt(100)+1;

            if(i<=25){
                direction = "up";
            }
            if(i>25 && i<=50){
                direction = "down";
            }
            if(i>50 && i<=75){
                direction = "left";
            }
            if(i>75 && i<100){
                direction = "right";
            }
            actionLockCounter = 0;
        }
    }

    @Override
    public void damageReaction() {
        super.damageReaction();
        actionLockCounter = 0;
        //in momentul in care este atacat daca protagonistul vine spre monstru, acesta se da inapoi
        direction = gp.player.direction;

    }
}
