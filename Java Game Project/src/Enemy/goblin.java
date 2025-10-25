package Enemy;

import entity.Entity;
import graphics.Assets;
import main.GamePanel;
import java.util.Random;

public class goblin extends Entity {

    public goblin(GamePanel gp) {
        //constructorul de la entity
        super(gp);
        //dau valori proprietatilor ce il caracterizeaza
        type = 1;
        name = "Goblin";
        speed = 1;
        maxLife = 6;
        life = maxLife;
        score = 20;
        //valorile patratului care semnifica solidArea, partea cu care interactioneaza
        solidArea.x = 10;
        solidArea.y = 18;
        solidArea.width = 35;
        solidArea.height = 35;
        solidAreaDefaultX = solidArea.x;
        solidAreaDefaultY = solidArea.y;
        //obtin imaginile de pe sprite
        getImage();

    }
    public void getImage(){
        up1 = Assets.enemyUp1;
        up2 = Assets.enemyUp2;
        up3 = Assets.enemyUp3;
        down1 = Assets.enemyDown1;
        down2 = Assets.enemyDown2;
        down3 = Assets.enemyDown3;
        left1 = Assets.enemyLeft1;
        left2 = Assets.enemyLeft2;
        left3 = Assets.enemyLeft3;
        right1 = Assets.enemyRight1;
        right2 = Assets.enemyRight2;
        right3 = Assets.enemyRight3;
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
        direction = gp.player.direction;

    }

}