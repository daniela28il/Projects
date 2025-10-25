package Object;

import entity.Entity;
import graphics.Assets;
import main.GamePanel;

public class OBJ_TORNADO extends Entity {

    public OBJ_TORNADO(GamePanel gp) {
        //constructorul din clasa principala
        super(gp);
        name = "Tornado";
        //ii dau imaginea
        down1 = Assets.tornado;
        //setez coliziunea
        collision=true;
    }
}
