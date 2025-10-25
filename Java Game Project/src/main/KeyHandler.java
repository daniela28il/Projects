package main;

import java.awt.event.KeyEvent;
import java.awt.event.KeyListener;

public class KeyHandler implements KeyListener {

    GamePanel gp;
    public boolean up, down, left, right, enter;
    public KeyHandler(GamePanel gp) {
        this.gp = gp;
    }

    @Override
    public void keyTyped(KeyEvent e) {

    }

    @Override
    public void keyPressed(KeyEvent e) {
        int code = e.getKeyCode();

        //title state
        if (gp.gameState == gp.titleState) {
            if (code == KeyEvent.VK_UP) {
                gp.ui.commandNum--;
                if (gp.ui.commandNum < 0) {
                    gp.ui.commandNum = 2;
                }
            }
            if (code == KeyEvent.VK_DOWN) {
                gp.ui.commandNum++;
                if (gp.ui.commandNum > 2) {
                    gp.ui.commandNum = 0;
                }
            }
            if (code == KeyEvent.VK_ENTER) {
                if (gp.ui.commandNum == 0) {
                    gp.gameState = gp.playState;
                }
                if (gp.ui.commandNum == 1) {
                    gp.gameState = gp.rulesState;
                }
                if (gp.ui.commandNum == 2) {
                    System.exit(0);
                }
            }
        }
        //play state
        else if (gp.gameState == gp.playState) {
            if (code == KeyEvent.VK_UP) {
                up = true;
            }
            if (code == KeyEvent.VK_DOWN) {
                down = true;
            }
            if (code == KeyEvent.VK_LEFT) {
                left = true;
            }
            if (code == KeyEvent.VK_RIGHT) {
                right = true;
            }
            if (code == KeyEvent.VK_BACK_SPACE) {
                gp.gameState = gp.pauseState;
            }
            if (code == KeyEvent.VK_ENTER) {
                enter = true;
            }
            if (code == KeyEvent.VK_ESCAPE) {
                gp.gameState = gp.optionsState;
            }

        } else if (gp.gameState == gp.pauseState) {
            if (code == KeyEvent.VK_BACK_SPACE) {
                gp.gameState = gp.playState;
            }
        } else if (gp.gameState == gp.gameOverState) {
            if (code == KeyEvent.VK_UP) {
                gp.ui.commandNum--;
                if (gp.ui.commandNum < 0) {
                    gp.ui.commandNum = 1;
                }
            }
            if (code == KeyEvent.VK_DOWN) {
                gp.ui.commandNum++;
                if (gp.ui.commandNum > 1) {
                    gp.ui.commandNum = 0;
                }
            }
            if (code == KeyEvent.VK_ENTER) {
                if (gp.ui.commandNum == 0) {
                    gp.gameState = gp.playState;
                    gp.retry();
                } else if (gp.ui.commandNum == 1) {
                    gp.gameState = gp.titleState;
                    gp.restart();
                }
            }
        }
        else if(gp.gameState == gp.optionsState){
            if(code == KeyEvent.VK_ESCAPE) {
                gp.gameState = gp.playState;
            }
            if(code == KeyEvent.VK_UP){
                gp.ui.commandNum--;
                if(gp.ui.commandNum<0){
                    gp.ui.commandNum = 2;
                }
            }
            if(code == KeyEvent.VK_DOWN){
                gp.ui.commandNum++;
                if(gp.ui.commandNum>2){
                    gp.ui.commandNum = 0;
                }
            }
            if (code == KeyEvent.VK_ENTER) {
                if (gp.ui.commandNum == 0) {
                    gp.player.Restart(0);
                    gp.gameState = gp.playState;

                }
                if (gp.ui.commandNum == 1) {
                    gp.gameState = gp.playState;
                }
                if (gp.ui.commandNum == 2) {
                    System.exit(0);
                }
            }
        } else if(gp.gameState == gp.rulesState) {
            if(code == KeyEvent.VK_ESCAPE){
                gp.gameState = gp.titleState;
            }
        }
    }

    @Override
    public void keyReleased(KeyEvent e) {
        int code = e.getKeyCode();
        if (code == KeyEvent.VK_UP) {
            up = false;
        }
        if (code == KeyEvent.VK_DOWN) {
            down = false;
        }
        if (code == KeyEvent.VK_LEFT) {
            left = false;
        }
        if (code == KeyEvent.VK_RIGHT) {
            right = false;
        }

    }
}
