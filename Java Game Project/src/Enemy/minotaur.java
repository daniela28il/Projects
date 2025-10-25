package Enemy;

import entity.Entity;
import graphics.Assets;
import main.GamePanel;

import java.util.Random;

public class minotaur extends Entity {

    public minotaur(GamePanel gp) {
        //constructorul de la entity
        super(gp);
        //initializez proprietatile
        type = 1;
        name = "Minotaur";
        speed = 7;
        maxLife = 12;
        life = maxLife;
        score = 100;
        //valorile patratului care semnifica solidArea, partea cu care interactioneaza
        solidArea.x = 3;
        solidArea.y = 18;
        solidArea.width = 42;
        solidArea.height = 30;
        solidAreaDefaultX = solidArea.x;
        solidAreaDefaultY = solidArea.y;
        //obtin imaginile de pe sprite
        getImage();

    }
    public void getImage(){
        up1 = Assets.enemy2Up1;
        up2 = Assets.enemy2Up2;
        up3 = Assets.enemy2Up3;
        down1 = Assets.enemy2Down1;
        down2 = Assets.enemy2Down2;
        down3 = Assets.enemy2Down3;
        left1 = Assets.enemy2Left1;
        left2 = Assets.enemy2Left2;
        left3 = Assets.enemy2Left3;
        right1 = Assets.enemy2Right1;
        right2 = Assets.enemy2Right2;
        right3 = Assets.enemy2Right3;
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
            if(i>75 && i< 100){
                direction = "right";
            }
            actionLockCounter = 0;
        }
    }

    @Override
    public void damageReaction() {
        super.damageReaction();
        actionLockCounter = 0;
        direction = gp.player.direction;

    }
}
