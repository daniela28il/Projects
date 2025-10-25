package entity;
import graphics.Assets;
import main.ExceptionClass;
import main.GamePanel;
import main.KeyHandler;
import java.awt.*;

public class Player extends Entity {
    GamePanel gp;
    KeyHandler key;
    public int screenX;
    public int screenY;
    public int level = 1;

    public Player(GamePanel gp, KeyHandler key) {
        //costructorul clasei de baza
        super(gp);
        this.gp = gp;
        this.key = key;

        screenX = gp.width / 2 - gp.tileSize / 2;
        screenY = gp.height / 2 - gp.tileSize / 2;
        //setez solid area
        solidArea = new Rectangle(8, 16, 25, 25);
        solidAreaDefaultX = solidArea.x;
        solidAreaDefaultY = solidArea.y;
        //setez aria de atac
        attackArea.width = 36;
        attackArea.height = 36;
        //setez valorile
        setValues();
    }

    public void setValues() {
        //pozitia de start a personajului la inceputul fiecarui nivel
        worldX = 24 * gp.tileSize;
        worldY = 28 * gp.tileSize;
        //setez principalele proprietati
        speed = 4;
        direction = "down";

        //player status
        maxLife = 6;
        life = maxLife;
    }

    //functie necesara in momentul in care trec un nivel
    public void restoreLife() {
        life = maxLife;
        invincible = false;
    }

    //functii necesare pentru a transmite pozitia curenta a jucatorului in baza de date
    public int getPositionX(){
        return worldX;
    }
    public int getPositionY(){
        return worldY;
    }

    public void update() {
        if (attacking ) {
            attacking();
        } else if (key.up || key.down || key.left || key.right|| key.enter ) {
            if (key.up ) {
                direction = "up";
            } else if (key.down ) {
                direction = "down";
            } else if (key.left) {
                direction = "left";
            } else if (key.right ) {
                direction = "right";
            }


            //check tile collision
            collisionOn = false;
            //incerc sa vad interactiunea cu dalele si daca trece de margini jocul continua, doar se da restart
            try {
                gp.cChecker.CheckTile(this);
            }catch (ExceptionClass e){
                e.printStackTrace();
                Restart(1);
            }
            //check object collision
            int objIndex = gp.cChecker.checkObject(this, true);
            if(objIndex != 999){
                setValues();
            }

            //check monster collision
            int monsterIndex = gp.cChecker.checkEntity(this, gp.monster);
            contactEnemy(monsterIndex);


            //if collision= false, player can't move
            if (!collisionOn && !key.enter) {
                if (key.up || key.down || key.left || key.right) {
                    switch (direction) {
                        case "up" -> worldY -= speed;
                        case "down" -> worldY += speed;
                        case "left" -> worldX -= speed;
                        case "right" -> worldX += speed;
                    }
                }
            }
            if (gp.key.enter)
                attacking = true;
            gp.key.enter = false;
            spriteCounter++;
            if (spriteCounter > 10) {
                if (spriteNum == 1) {
                    spriteNum = 2;
                } else if (spriteNum == 2) {
                    spriteNum = 3;
                } else if (spriteNum == 3) {
                    spriteNum = 1;
                }
                spriteCounter = 0;
            }

            if (invincible) {
                invincibleCounter++;
                if (invincibleCounter > 60) {
                    invincible = false;
                    invincibleCounter = 0;
                }
            }
        }
        if (life <= 0) {
            gp.gameState = gp.gameOverState;
        }
        if (gp.monster[0] != null) {
            if (collisionPortal && gp.monster[0].life > 0)
            {
                collisionPortal = false;
            }
        }
        nextLevel();

    }
    public void nextLevel() {
        if (collisionPortal && gp.monster[0] == null) {
            if(level == 1 || level == 2) {
                collisionPortal = false;
                worldX = 24 * gp.tileSize;
                worldY = 28 * gp.tileSize;
                speed = 4;
                restoreLife();
                direction = "down";
                gp.monster[0] = null;
                gp.obj[0] = null;
                gp.obj[1] = null;
            }
            //daca s a trecut primul nivel merg la a doua mapa
            if (level == 1) {
                gp.tileM.loadMap("/maps/Level2Map.csv");
                gp.aSetter.setEnemy2();
                gp.aSetter.setObject1();
                level++;
            }
            //daca s a trecut al doilea nivel se trece la a doua mapa
            else if (level == 2) {
                gp.tileM.loadMap("/maps/Level3Map.csv");
                gp.aSetter.setEnemy3();
                gp.aSetter.setObject2();
                level++;
            }
            //daca s a trecut al treilea nivel s a castigat jocul
            else if(level == 3) {
                gp.YouWonState = true;
            }
        }
    }

    public void attacking() {
        spriteCounter++;
        if (spriteCounter <= 5) {
            spriteNum = 1;
        }
        if (spriteCounter > 5 && spriteCounter <= 25) {
            spriteNum = 2;
            int currentWorldX = worldX;
            int currentWorldY = worldY;
            int solidAreaWidth = solidArea.width;
            int solidAreaHeight = solidArea.height;

            switch (direction) {
                case "up" -> worldY -= attackArea.height;
                case "down" -> worldY += attackArea.height;
                case "left" -> worldX -= attackArea.width;
                case "right" -> worldX += attackArea.width;
            }
            solidArea.width = attackArea.width;
            solidArea.height = attackArea.height;
            int monsterIndex = gp.cChecker.checkEntity(this, gp.monster);
            damageMonster(monsterIndex);

            worldX = currentWorldX;
            worldY = currentWorldY;
            solidArea.width = solidAreaWidth;
            solidArea.height = solidAreaHeight;
        }
        if (spriteCounter > 25 && spriteCounter <= 75) {
            spriteNum = 3;
        }
        if (spriteCounter > 75) {
            spriteNum = 1;
            spriteCounter = 0;
            attacking = false;
        }
    }

    public void Restart(int i) {
        if (i != 999) {
            setValues();//merge la valorile initiale
        }
    }

    public void contactEnemy(int i) {
        if (i != 999) {
            if (!invincible) {
                life -= 1;
                invincible = true;
            }

        }
    }

    public void damageMonster(int i) {
        if (i != 999) {
            if (!gp.monster[i].invincible) {
                gp.monster[i].life -= 1;
                gp.monster[i].invincible = true;
                gp.monster[i].damageReaction();

                if (gp.monster[i].life <= 0) {
                    gp.monster[i].dying = true;
                }

            }
        }
    }

    public void draw(Graphics2D g2) {
        int x = screenX;
        int y = screenY;
        if (screenX > worldX) {
            x = worldX;
        }
        if (screenY > worldY) {
            y = worldY;
        }
        int RightOffset = gp.width - screenX;
        if (RightOffset > gp.worldWidth - worldX) {
            x = gp.width - (gp.worldWidth - worldX);
        }
        int BottomOffset = gp.height - screenY;
        if (BottomOffset > gp.worldHeight - worldY) {
            y = gp.height - (gp.worldHeight - worldY);
        }
        switch (direction) {
            case "up" -> {
                if (!attacking) {
                    if (spriteNum == 1) {
                        up = Assets.up1;
                    }
                    if (spriteNum == 2) {
                        up = Assets.up2;
                    }
                    if (spriteNum == 3) {
                        up = Assets.up3;
                    }
                }
                if (attacking) {
                    if (spriteNum == 1) {
                        up = Assets.attackUp1;
                    }
                    if (spriteNum == 2) {
                        up = Assets.attackUp2;
                    }
                    if (spriteNum == 3) {
                        up = Assets.attackUp3;
                    }
                }
                if (invincible) {
                    g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, 0.3f));
                }
                g2.drawImage(up, x, y, null);
                g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, 1f));
            }
            case "down" -> {
                if (!attacking) {
                    if (spriteNum == 1) {
                        down = Assets.down1;
                    }
                    if (spriteNum == 2) {
                        down = Assets.down2;
                    }
                    if (spriteNum == 3) {
                        down = Assets.down3;
                    }
                }
                if (attacking) {
                    if (spriteNum == 1) {
                        down = Assets.attackDown1;
                    }
                    if (spriteNum == 2) {
                        down = Assets.attackDown2;
                    }
                    if (spriteNum == 3) {
                        down = Assets.attackDown3;
                    }
                }
                if (invincible) {
                    g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, 0.3f));
                }
                g2.drawImage(down, x, y, null);
                g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, 1f));
            }
            case "left" -> {
                if (!attacking) {
                    if (spriteNum == 1) {
                        left = Assets.left1;
                    }
                    if (spriteNum == 2) {
                        left = Assets.left2;
                    }
                    if (spriteNum == 3) {
                        left = Assets.left3;
                    }
                }
                if (attacking) {
                    if (spriteNum == 1) {
                        left = Assets.attackLeft1;
                    }
                    if (spriteNum == 2) {
                        left = Assets.attackLeft2;
                    }
                    if (spriteNum == 3) {
                        left = Assets.attackLeft3;
                    }
                }
                if (invincible) {
                    g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, 0.3f));
                }
                g2.drawImage(left, x, y, null);
                g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, 1f));
            }
            case "right" -> {
                if (!attacking) {
                    if (spriteNum == 1) {
                        right = Assets.right1;
                    }
                    if (spriteNum == 2) {
                        right = Assets.right2;
                    }
                    if (spriteNum == 3) {
                        right = Assets.right3;
                    }
                }
                if (attacking) {
                    if (spriteNum == 1) {
                        right = Assets.attackRight1;
                    }
                    if (spriteNum == 2) {
                        right = Assets.attackRight2;
                    }
                    if (spriteNum == 3) {
                        right = Assets.attackRight3;
                    }
                }
                if (invincible) {
                    g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, 0.3f));
                }
                g2.drawImage(right, x, y, null);
                g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, 1f));
            }
        }

    }
}
