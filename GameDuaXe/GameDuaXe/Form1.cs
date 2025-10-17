using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameDuaXe
{
    public partial class frmGame : Form
    {
        int roadSpeed;
        int trafficSpeed;
        int playerSpeed = 15;
        int score;
        int carImage;
        int lives = 3;  //Xe của người chơi sẽ có sẵn 3 mạng
        int nitroEnergy = 0; //Năng lượng nitro hiện tại, bắt đầu từ 0
        bool isNitroActive = false; //Trạng thái kích hoạt nitro
        int originalRoadSpeed; //Lưu tốc độ đường gốc
        int originalTrafficSpeed; //Lưu tốc độ xe cộ gốc
        int originalPlayerSpeed; //Lưu tốc độ người chơi gốc
        Random rand = new Random();
        Random carPosition = new Random();
        bool goleft, goright;
        public frmGame()
        {
            InitializeComponent();
        }

        private void keyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goleft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = false;
            }
        }

        private void keyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goleft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = true;
            }
            if (e.KeyCode == Keys.Space && nitroEnergy == 100 && !isNitroActive)
            {
                ActivateNitro();
            }
        }

        private void ActivateNitro()
        {
            isNitroActive = true;

            //Lưu lại tốc độ hiện tại
            originalRoadSpeed = roadSpeed;
            originalTrafficSpeed = trafficSpeed;
            originalPlayerSpeed = playerSpeed;

            //Tăng tốc đột ngột
            roadSpeed = 55;
            trafficSpeed = 55; //Giảm tốc độ xe cộ để cảm giác vượt qua chúng
            playerSpeed = 55;
        }

        private void DeactivateNitro()
        {
            isNitroActive = false;

            //Phục hồi lại tốc độ ban đầu
            roadSpeed = originalRoadSpeed;
            trafficSpeed = originalTrafficSpeed;
            playerSpeed = originalPlayerSpeed;

            //Đảm bảo năng lượng về 0
            nitroEnergy = 0;
            prgNangLuong.Value = 0;
        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            txtScore.Text = "Score: " + score;

            if (goleft == true && player.Left > 10)
            {
                player.Left -= playerSpeed;
            }
            if (goright == true && player.Left < 415)
            {
                player.Left += playerSpeed;
            }

            roadTrack1.Top += roadSpeed;
            roadTrack2.Top += roadSpeed;
            tree1.Top += roadSpeed;
            tree2.Top += roadSpeed;

            if (roadTrack2.Top > 519)
            {
                roadTrack2.Top = -519;
            }
            if (roadTrack1.Top > 519)
            {
                roadTrack1.Top = -519;
            }
            if (tree2.Top > 519)
            {
                tree2.Top = -519;
            }
            if (tree1.Top > 519)
            {
                tree1.Top = -519;
            }

            AI1.Top += trafficSpeed;
            AI2.Top += trafficSpeed;
            AI3.Top += trafficSpeed;

            if (AI1.Top > 530)
            {
                changeAIcars(AI1);
            }

            if (AI2.Top > 530)
            {
                changeAIcars(AI2);
            }

            if (AI3.Top > 530)
            {
                changeAIcars(AI3);
            }
            bonus.Top += trafficSpeed;

            if (bonus.Top > 530)
            {
                bonus.Top = carPosition.Next(100, 400) * -1;
                bonus.Left = carPosition.Next(50, 400); //Vị trí ngẫu nhiên
            }

            if (player.Bounds.IntersectsWith(bonus.Bounds))
            {
                nitroEnergy = Math.Min(100, nitroEnergy + 20);
                prgNangLuong.Value = nitroEnergy;
                ResetBonus();
            }

            if (isNitroActive)
            {
                nitroEnergy -= 4; //Giảm 4 năng lượng mỗi tick
                prgNangLuong.Value = nitroEnergy;

                if (nitroEnergy <= 0)
                {
                    DeactivateNitro();
                }
            }

            if (player.Bounds.IntersectsWith(AI1.Bounds) || player.Bounds.IntersectsWith(AI2.Bounds) || player.Bounds.IntersectsWith(AI3.Bounds))
            {
                if (isNitroActive)
                {
                    //Nếu đang nitro, không mất mạng. Chỉ tắt nitro và "phá hủy" xe AI.
                    score += 50; // Thưởng điểm vì phá xe địch

                    //Tạo lại chiếc xe AI vừa va chạm
                    if (player.Bounds.IntersectsWith(AI1.Bounds)) changeAIcars(AI1);
                    if (player.Bounds.IntersectsWith(AI2.Bounds)) changeAIcars(AI2);
                    if (player.Bounds.IntersectsWith(AI3.Bounds)) changeAIcars(AI3);
                }
                else
                {
                    lives--;
                    txtLives.Text = "Lives: " + lives;
                    if (lives > 0)
                    {
                        gameTimer.Stop();
                        MessageBox.Show("Bạn còn " + lives + " mạng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetAfterHit();
                        gameTimer.Start();
                    }
                    else
                    {
                        gameOver();
                    }
                }
            }
            if (!isNitroActive)
            {
                if (score >= 0 && score < 5000)
                {
                    award.Image = Properties.Resources.result_gameover;
                }

                if (score >= 5000 && score < 10000)
                {
                    award.Image = Properties.Resources.bronze;
                    roadSpeed = 20;
                    trafficSpeed = 25;
                }

                if (score >= 10000 && score < 20000)
                {
                    award.Image = Properties.Resources.silver;
                    roadSpeed = 25;
                    trafficSpeed = 30;
                }

                if (score >= 20000)
                {
                    award.Image = Properties.Resources.gold;
                    trafficSpeed = 30;
                    roadSpeed = 35;
                }
            }
            if (isNitroActive)
            {
                score += 25;
            }
            else
            {
                score += 1;
            }
        }
        private void changeAIcars(PictureBox tempCar)
        {

            carImage = rand.Next(1, 9);

            switch (carImage)
            {

                case 1:
                    tempCar.Image = Properties.Resources.ambulance;
                    break;
                case 2:
                    tempCar.Image = Properties.Resources.carGreen;
                    break;
                case 3:
                    tempCar.Image = Properties.Resources.carGrey;
                    break;
                case 4:
                    tempCar.Image = Properties.Resources.carOrange;
                    break;
                case 5:
                    tempCar.Image = Properties.Resources.carPink;
                    break;
                case 6:
                    tempCar.Image = Properties.Resources.CarRed;
                    break;
                case 7:
                    tempCar.Image = Properties.Resources.carYellow;
                    break;
                case 8:
                    tempCar.Image = Properties.Resources.TruckBlue;
                    break;
                case 9:
                    tempCar.Image = Properties.Resources.TruckWhite;
                    break;
            }
            bool overlap;   //Chống các xe AI được tạo ra đè lên nhau
            do
            {
                overlap = false;

                tempCar.Top = carPosition.Next(100, 400) * -1;

                if ((string)tempCar.Tag == "carLeft")
                {
                    tempCar.Left = carPosition.Next(5, 200);
                }
                if ((string)tempCar.Tag == "carRight")
                {
                    tempCar.Left = carPosition.Next(245, 422);
                }

                if (tempCar.Bounds.IntersectsWith(AI1.Bounds) && tempCar != AI1) overlap = true;
                if (tempCar.Bounds.IntersectsWith(AI2.Bounds) && tempCar != AI2) overlap = true;
                if (tempCar.Bounds.IntersectsWith(AI3.Bounds) && tempCar != AI3) overlap = true;

            } while (overlap);
        }

        private void ResetBonus()
        {
            bool overlap;
            do
            {
                overlap = false;
                int x = rand.Next(50, 400);
                int y = rand.Next(100, 400) * -1;
                bonus.Location = new Point(x, y);

                //Check không đè lên player và xe AI
                if (bonus.Bounds.IntersectsWith(player.Bounds)) overlap = true;
                if (bonus.Bounds.IntersectsWith(AI1.Bounds)) overlap = true;
                if (bonus.Bounds.IntersectsWith(AI2.Bounds)) overlap = true;
                if (bonus.Bounds.IntersectsWith(AI3.Bounds)) overlap = true;

            } while (overlap);
        }
        private void gameOver()
        {
            //playSound();
            gameTimer.Stop();
            explosion.Visible = true;
            player.Controls.Add(explosion);
            explosion.Location = new Point(-8, 5);
            explosion.BackColor = Color.Transparent;

            award.Visible = true;
            award.BringToFront();

            btnStart.Enabled = true;
            //Lấy điểm cũ từ SQL
            string strSQL = $@"SELECT Diem FROM NguoiChoi WHERE TaiKhoan = N'{frmDangNhap.TaiKhoan}'";
            int diemCu = int.Parse(ConnectSQL.ExecuteScalar_string(strSQL));

            //So sánh và cập nhật nếu điểm mới cao hơn
            if (score > diemCu)
            {
                string strSQLup = $@"UPDATE NguoiChoi SET Diem = {score}
                          WHERE TaiKhoan = N'{frmDangNhap.TaiKhoan}'";
                ConnectSQL.RunQuery(strSQLup);
            }
            DialogResult result = MessageBox.Show("Bạn có muốn chơi tiếp chứ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                this.Hide();  //Ẩn form game hiện tại
                frmMenu menu = new frmMenu();
                menu.Show();  //Quay lại menu
            }
            else
            {
                
            }
        }

        private void restartGame(object sender, EventArgs e)
        {
            ResetGame();
        }

        

        private void ResetGame()
        {

            btnStart.Enabled = false;
            explosion.Visible = false;
            award.Visible = false;
            goleft = false;
            goright = false;
            score = 0;
            lives = 3;
            txtLives.Text = "Lives: " + lives;
            award.Image = Properties.Resources.bronze;

            roadSpeed = 15;
            trafficSpeed = 15;
            playerSpeed = 15;

            isNitroActive = false;
            nitroEnergy = 0;
            prgNangLuong.Maximum = 100; //Thiết lập giá trị max cho progress bar
            prgNangLuong.Value = 0;     //Đưa giá trị về 0

            AI1.Top = carPosition.Next(200, 500) * -1;
            AI1.Left = carPosition.Next(5, 200);

            AI2.Top = carPosition.Next(200, 500) * -1;
            AI2.Left = carPosition.Next(245, 422);

            AI3.Top = carPosition.Next(200, 500) * -1;
            AI3.Left = carPosition.Next(316, 324);

            gameTimer.Start();
        }

        private void ResetAfterHit()
        {
            AI1.Top = carPosition.Next(200, 500) * -1;
            AI1.Left = carPosition.Next(5, 200);

            AI2.Top = carPosition.Next(200, 500) * -1;
            AI2.Left = carPosition.Next(245, 422);

            AI3.Top = carPosition.Next(200, 500) * -1;
            AI3.Left = carPosition.Next(316, 324);

            bonus.Top = carPosition.Next(100, 400) * -1;
            bonus.Left = carPosition.Next(50, 400);
        }

        
    }
}
