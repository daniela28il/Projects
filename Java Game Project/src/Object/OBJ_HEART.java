package Object;

import entity.Entity;
import graphics.Assets;
import main.GamePanel;

public class OBJ_HEART extends Entity {
    public OBJ_HEART(GamePanel gp) {
        //construtorul de baza
        super(gp);
        name = "Hearts";
        //ii dau imaginile decupate de pe sprite
        image = Assets.full;
        image1 = Assets.empty;
        image2 = Assets.half;
    }
}
