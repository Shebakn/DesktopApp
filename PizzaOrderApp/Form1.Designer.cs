namespace WindowsFormsApp4
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.grbPizzaSize = new System.Windows.Forms.GroupBox();
            this.rdLarge = new System.Windows.Forms.RadioButton();
            this.rdMadium = new System.Windows.Forms.RadioButton();
            this.rdbSmall = new System.Windows.Forms.RadioButton();
            this.grbCrustType = new System.Windows.Forms.GroupBox();
            this.rdThickCrust = new System.Windows.Forms.RadioButton();
            this.rdThinCrust = new System.Windows.Forms.RadioButton();
            this.grbWhereToEat = new System.Windows.Forms.GroupBox();
            this.rdbTakeOut = new System.Windows.Forms.RadioButton();
            this.rdbEatIn = new System.Windows.Forms.RadioButton();
            this.grbToppings = new System.Windows.Forms.GroupBox();
            this.chkGreenPeppers = new System.Windows.Forms.CheckBox();
            this.chkOlvies = new System.Windows.Forms.CheckBox();
            this.chkOnions = new System.Windows.Forms.CheckBox();
            this.chkTomatos = new System.Windows.Forms.CheckBox();
            this.chkMushrooms = new System.Windows.Forms.CheckBox();
            this.chkExtraChees = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.labTopping1 = new System.Windows.Forms.Label();
            this.labPizzaWhereToEat = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.labToppings = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.labPizzaCrustType = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.labPizzaSize = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.grPrice = new System.Windows.Forms.GroupBox();
            this.labPrice = new System.Windows.Forms.Label();
            this.btnOrder = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.labTopping = new System.Windows.Forms.Label();
            this.grbPizzaSize.SuspendLayout();
            this.grbCrustType.SuspendLayout();
            this.grbWhereToEat.SuspendLayout();
            this.grbToppings.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grPrice.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Snap ITC", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label1.Location = new System.Drawing.Point(263, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(358, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Order Your Pizza";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // grbPizzaSize
            // 
            this.grbPizzaSize.Controls.Add(this.rdLarge);
            this.grbPizzaSize.Controls.Add(this.rdMadium);
            this.grbPizzaSize.Controls.Add(this.rdbSmall);
            this.grbPizzaSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grbPizzaSize.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbPizzaSize.ForeColor = System.Drawing.Color.SaddleBrown;
            this.grbPizzaSize.Location = new System.Drawing.Point(34, 141);
            this.grbPizzaSize.Name = "grbPizzaSize";
            this.grbPizzaSize.Size = new System.Drawing.Size(201, 95);
            this.grbPizzaSize.TabIndex = 6;
            this.grbPizzaSize.TabStop = false;
            this.grbPizzaSize.Text = "Pizza size";
            // 
            // rdLarge
            // 
            this.rdLarge.AutoSize = true;
            this.rdLarge.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdLarge.Location = new System.Drawing.Point(22, 77);
            this.rdLarge.Name = "rdLarge";
            this.rdLarge.Size = new System.Drawing.Size(68, 21);
            this.rdLarge.TabIndex = 8;
            this.rdLarge.TabStop = true;
            this.rdLarge.Tag = "30";
            this.rdLarge.Text = "Large";
            this.rdLarge.UseVisualStyleBackColor = true;
            this.rdLarge.CheckedChanged += new System.EventHandler(this.rdLarge_CheckedChanged);
            // 
            // rdMadium
            // 
            this.rdMadium.AutoSize = true;
            this.rdMadium.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdMadium.Location = new System.Drawing.Point(22, 52);
            this.rdMadium.Name = "rdMadium";
            this.rdMadium.Size = new System.Drawing.Size(82, 21);
            this.rdMadium.TabIndex = 7;
            this.rdMadium.TabStop = true;
            this.rdMadium.Tag = "20";
            this.rdMadium.Text = "Madium";
            this.rdMadium.UseVisualStyleBackColor = true;
            this.rdMadium.CheckedChanged += new System.EventHandler(this.rdMadium_CheckedChanged);
            // 
            // rdbSmall
            // 
            this.rdbSmall.AutoSize = true;
            this.rdbSmall.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbSmall.Location = new System.Drawing.Point(22, 25);
            this.rdbSmall.Name = "rdbSmall";
            this.rdbSmall.Size = new System.Drawing.Size(66, 21);
            this.rdbSmall.TabIndex = 6;
            this.rdbSmall.TabStop = true;
            this.rdbSmall.Tag = "10";
            this.rdbSmall.Text = "Small";
            this.rdbSmall.UseVisualStyleBackColor = true;
            this.rdbSmall.CheckedChanged += new System.EventHandler(this.rdSmall_CheckedChanged);
            // 
            // grbCrustType
            // 
            this.grbCrustType.Controls.Add(this.rdThickCrust);
            this.grbCrustType.Controls.Add(this.rdThinCrust);
            this.grbCrustType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grbCrustType.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbCrustType.ForeColor = System.Drawing.Color.SaddleBrown;
            this.grbCrustType.Location = new System.Drawing.Point(34, 270);
            this.grbCrustType.Name = "grbCrustType";
            this.grbCrustType.Size = new System.Drawing.Size(201, 106);
            this.grbCrustType.TabIndex = 7;
            this.grbCrustType.TabStop = false;
            this.grbCrustType.Text = "Crust Typy";
            // 
            // rdThickCrust
            // 
            this.rdThickCrust.AutoSize = true;
            this.rdThickCrust.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdThickCrust.Location = new System.Drawing.Point(22, 62);
            this.rdThickCrust.Name = "rdThickCrust";
            this.rdThickCrust.Size = new System.Drawing.Size(117, 21);
            this.rdThickCrust.TabIndex = 7;
            this.rdThickCrust.TabStop = true;
            this.rdThickCrust.Tag = "10";
            this.rdThickCrust.Text = "Thick Crust";
            this.rdThickCrust.UseVisualStyleBackColor = true;
            this.rdThickCrust.CheckedChanged += new System.EventHandler(this.rdThickCrust_CheckedChanged);
            // 
            // rdThinCrust
            // 
            this.rdThinCrust.AutoSize = true;
            this.rdThinCrust.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdThinCrust.Location = new System.Drawing.Point(22, 35);
            this.rdThinCrust.Name = "rdThinCrust";
            this.rdThinCrust.Size = new System.Drawing.Size(108, 21);
            this.rdThinCrust.TabIndex = 6;
            this.rdThinCrust.TabStop = true;
            this.rdThinCrust.Tag = "10";
            this.rdThinCrust.Text = "Thin Crust";
            this.rdThinCrust.UseVisualStyleBackColor = true;
            this.rdThinCrust.CheckedChanged += new System.EventHandler(this.rdThinCrust_CheckedChanged);
            // 
            // grbWhereToEat
            // 
            this.grbWhereToEat.Controls.Add(this.rdbTakeOut);
            this.grbWhereToEat.Controls.Add(this.rdbEatIn);
            this.grbWhereToEat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grbWhereToEat.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbWhereToEat.ForeColor = System.Drawing.Color.SaddleBrown;
            this.grbWhereToEat.Location = new System.Drawing.Point(295, 270);
            this.grbWhereToEat.Name = "grbWhereToEat";
            this.grbWhereToEat.Size = new System.Drawing.Size(201, 106);
            this.grbWhereToEat.TabIndex = 8;
            this.grbWhereToEat.TabStop = false;
            this.grbWhereToEat.Text = "Where To Eat";
            // 
            // rdbTakeOut
            // 
            this.rdbTakeOut.AutoSize = true;
            this.rdbTakeOut.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbTakeOut.Location = new System.Drawing.Point(22, 62);
            this.rdbTakeOut.Name = "rdbTakeOut";
            this.rdbTakeOut.Size = new System.Drawing.Size(95, 21);
            this.rdbTakeOut.TabIndex = 7;
            this.rdbTakeOut.TabStop = true;
            this.rdbTakeOut.Tag = "";
            this.rdbTakeOut.Text = "Take Out";
            this.rdbTakeOut.UseVisualStyleBackColor = true;
            this.rdbTakeOut.CheckedChanged += new System.EventHandler(this.rdbTakeOut_CheckedChanged);
            // 
            // rdbEatIn
            // 
            this.rdbEatIn.AutoSize = true;
            this.rdbEatIn.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbEatIn.Location = new System.Drawing.Point(22, 35);
            this.rdbEatIn.Name = "rdbEatIn";
            this.rdbEatIn.Size = new System.Drawing.Size(75, 21);
            this.rdbEatIn.TabIndex = 6;
            this.rdbEatIn.TabStop = true;
            this.rdbEatIn.Tag = "";
            this.rdbEatIn.Text = "Eat In";
            this.rdbEatIn.UseVisualStyleBackColor = true;
            this.rdbEatIn.CheckedChanged += new System.EventHandler(this.rddEatIn_CheckedChanged);
            // 
            // grbToppings
            // 
            this.grbToppings.Controls.Add(this.chkGreenPeppers);
            this.grbToppings.Controls.Add(this.chkOlvies);
            this.grbToppings.Controls.Add(this.chkOnions);
            this.grbToppings.Controls.Add(this.chkTomatos);
            this.grbToppings.Controls.Add(this.chkMushrooms);
            this.grbToppings.Controls.Add(this.chkExtraChees);
            this.grbToppings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grbToppings.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbToppings.ForeColor = System.Drawing.Color.SaddleBrown;
            this.grbToppings.Location = new System.Drawing.Point(295, 130);
            this.grbToppings.Name = "grbToppings";
            this.grbToppings.Size = new System.Drawing.Size(280, 106);
            this.grbToppings.TabIndex = 9;
            this.grbToppings.TabStop = false;
            this.grbToppings.Text = "Toppings";
            this.grbToppings.Enter += new System.EventHandler(this.grToppings_Enter);
            // 
            // chkGreenPeppers
            // 
            this.chkGreenPeppers.AutoSize = true;
            this.chkGreenPeppers.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkGreenPeppers.Location = new System.Drawing.Point(149, 79);
            this.chkGreenPeppers.Name = "chkGreenPeppers";
            this.chkGreenPeppers.Size = new System.Drawing.Size(135, 21);
            this.chkGreenPeppers.TabIndex = 14;
            this.chkGreenPeppers.Tag = "5";
            this.chkGreenPeppers.Text = "Green Peppers";
            this.chkGreenPeppers.UseVisualStyleBackColor = true;
            this.chkGreenPeppers.CheckedChanged += new System.EventHandler(this.chkGreenPeppers_CheckedChanged);
            // 
            // chkOlvies
            // 
            this.chkOlvies.AutoSize = true;
            this.chkOlvies.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOlvies.Location = new System.Drawing.Point(149, 53);
            this.chkOlvies.Name = "chkOlvies";
            this.chkOlvies.Size = new System.Drawing.Size(74, 21);
            this.chkOlvies.TabIndex = 13;
            this.chkOlvies.Tag = "5";
            this.chkOlvies.Text = "Olvies";
            this.chkOlvies.UseVisualStyleBackColor = true;
            this.chkOlvies.CheckedChanged += new System.EventHandler(this.chkOlvies_CheckedChanged);
            // 
            // chkOnions
            // 
            this.chkOnions.AutoSize = true;
            this.chkOnions.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOnions.Location = new System.Drawing.Point(149, 25);
            this.chkOnions.Name = "chkOnions";
            this.chkOnions.Size = new System.Drawing.Size(68, 21);
            this.chkOnions.TabIndex = 12;
            this.chkOnions.Tag = "5";
            this.chkOnions.Text = "Onins";
            this.chkOnions.UseVisualStyleBackColor = true;
            this.chkOnions.CheckedChanged += new System.EventHandler(this.chkOnins_CheckedChanged);
            // 
            // chkTomatos
            // 
            this.chkTomatos.AutoSize = true;
            this.chkTomatos.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTomatos.Location = new System.Drawing.Point(22, 79);
            this.chkTomatos.Name = "chkTomatos";
            this.chkTomatos.Size = new System.Drawing.Size(88, 21);
            this.chkTomatos.TabIndex = 11;
            this.chkTomatos.Tag = "5";
            this.chkTomatos.Text = "Tomatos";
            this.chkTomatos.UseVisualStyleBackColor = true;
            this.chkTomatos.CheckedChanged += new System.EventHandler(this.chkTomatos_CheckedChanged);
            // 
            // chkMushrooms
            // 
            this.chkMushrooms.AutoSize = true;
            this.chkMushrooms.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkMushrooms.Location = new System.Drawing.Point(22, 53);
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Size = new System.Drawing.Size(109, 21);
            this.chkMushrooms.TabIndex = 10;
            this.chkMushrooms.Tag = "5";
            this.chkMushrooms.Text = "Mushrooms";
            this.chkMushrooms.UseVisualStyleBackColor = true;
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.chkMushrooms_CheckedChanged);
            // 
            // chkExtraChees
            // 
            this.chkExtraChees.AutoSize = true;
            this.chkExtraChees.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkExtraChees.Location = new System.Drawing.Point(22, 25);
            this.chkExtraChees.Name = "chkExtraChees";
            this.chkExtraChees.Size = new System.Drawing.Size(121, 21);
            this.chkExtraChees.TabIndex = 9;
            this.chkExtraChees.Tag = "5";
            this.chkExtraChees.Text = "Extra Chees";
            this.chkExtraChees.UseVisualStyleBackColor = true;
            this.chkExtraChees.CheckedChanged += new System.EventHandler(this.chkExtraChees_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.labPizzaWhereToEat);
            this.groupBox1.Controls.Add(this.labTopping);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.labToppings);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.labPizzaCrustType);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.labPizzaSize);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.groupBox1.Location = new System.Drawing.Point(608, 141);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(229, 235);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Order Summary";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // labTopping1
            // 
            this.labTopping1.AutoSize = true;
            this.labTopping1.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labTopping1.Location = new System.Drawing.Point(490, 420);
            this.labTopping1.Name = "labTopping1";
            this.labTopping1.Size = new System.Drawing.Size(85, 17);
            this.labTopping1.TabIndex = 10;
            this.labTopping1.Text = "Pizza Size";
            this.labTopping1.Visible = false;
            this.labTopping1.Click += new System.EventHandler(this.lapTopping2_Click);
            // 
            // labPizzaWhereToEat
            // 
            this.labPizzaWhereToEat.AutoSize = true;
            this.labPizzaWhereToEat.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labPizzaWhereToEat.Location = new System.Drawing.Point(136, 206);
            this.labPizzaWhereToEat.Name = "labPizzaWhereToEat";
            this.labPizzaWhereToEat.Size = new System.Drawing.Size(85, 17);
            this.labPizzaWhereToEat.TabIndex = 8;
            this.labPizzaWhereToEat.Text = "Pizza Size";
            this.labPizzaWhereToEat.Click += new System.EventHandler(this.labPizzaWhereToEat_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 203);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 20);
            this.label5.TabIndex = 7;
            this.label5.Text = "Where to Eat:";
            // 
            // labToppings
            // 
            this.labToppings.AutoSize = true;
            this.labToppings.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labToppings.Location = new System.Drawing.Point(115, 113);
            this.labToppings.Name = "labToppings";
            this.labToppings.Size = new System.Drawing.Size(0, 17);
            this.labToppings.TabIndex = 6;
            this.labToppings.Visible = false;
            this.labToppings.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Toppings:";
            // 
            // labPizzaCrustType
            // 
            this.labPizzaCrustType.AutoSize = true;
            this.labPizzaCrustType.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labPizzaCrustType.Location = new System.Drawing.Point(122, 79);
            this.labPizzaCrustType.Name = "labPizzaCrustType";
            this.labPizzaCrustType.Size = new System.Drawing.Size(85, 17);
            this.labPizzaCrustType.TabIndex = 4;
            this.labPizzaCrustType.Text = "Pizza Size";
            this.labPizzaCrustType.Click += new System.EventHandler(this.labPizzaCrustType_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Crust Type:";
            // 
            // labPizzaSize
            // 
            this.labPizzaSize.AutoSize = true;
            this.labPizzaSize.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labPizzaSize.Location = new System.Drawing.Point(110, 41);
            this.labPizzaSize.Name = "labPizzaSize";
            this.labPizzaSize.Size = new System.Drawing.Size(90, 17);
            this.labPizzaSize.TabIndex = 2;
            this.labPizzaSize.Text = "Pizza Size:";
            this.labPizzaSize.Click += new System.EventHandler(this.labPizzaSize_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pizza Size:";
            // 
            // grPrice
            // 
            this.grPrice.Controls.Add(this.labPrice);
            this.grPrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grPrice.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grPrice.ForeColor = System.Drawing.Color.SaddleBrown;
            this.grPrice.Location = new System.Drawing.Point(628, 401);
            this.grPrice.Name = "grPrice";
            this.grPrice.Size = new System.Drawing.Size(201, 106);
            this.grPrice.TabIndex = 11;
            this.grPrice.TabStop = false;
            this.grPrice.Text = "Price";
            // 
            // labPrice
            // 
            this.labPrice.AutoSize = true;
            this.labPrice.Location = new System.Drawing.Point(69, 48);
            this.labPrice.Name = "labPrice";
            this.labPrice.Size = new System.Drawing.Size(62, 20);
            this.labPrice.TabIndex = 0;
            this.labPrice.Text = "label2";
            this.labPrice.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // btnOrder
            // 
            this.btnOrder.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrder.Location = new System.Drawing.Point(153, 474);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(113, 33);
            this.btnOrder.TabIndex = 12;
            this.btnOrder.Text = "Order Pizza";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Showcard Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(364, 474);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(113, 33);
            this.button2.TabIndex = 13;
            this.button2.Text = "Rest";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // labTopping
            // 
            this.labTopping.Font = new System.Drawing.Font("Snap ITC", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labTopping.Location = new System.Drawing.Point(7, 141);
            this.labTopping.Name = "labTopping";
            this.labTopping.Size = new System.Drawing.Size(214, 62);
            this.labTopping.TabIndex = 9;
            this.labTopping.Text = "Pizza Size";
            this.labTopping.Click += new System.EventHandler(this.label6_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.labTopping1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.grPrice);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grbToppings);
            this.Controls.Add(this.grbWhereToEat);
            this.Controls.Add(this.grbCrustType);
            this.Controls.Add(this.grbPizzaSize);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.SaddleBrown;
            this.Name = "Form1";
            this.RightToLeftLayout = true;
            this.Text = "Pizza order";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grbPizzaSize.ResumeLayout(false);
            this.grbPizzaSize.PerformLayout();
            this.grbCrustType.ResumeLayout(false);
            this.grbCrustType.PerformLayout();
            this.grbWhereToEat.ResumeLayout(false);
            this.grbWhereToEat.PerformLayout();
            this.grbToppings.ResumeLayout(false);
            this.grbToppings.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grPrice.ResumeLayout(false);
            this.grPrice.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grbPizzaSize;
        private System.Windows.Forms.RadioButton rdLarge;
        private System.Windows.Forms.RadioButton rdMadium;
        private System.Windows.Forms.RadioButton rdbSmall;
        private System.Windows.Forms.GroupBox grbCrustType;
        private System.Windows.Forms.RadioButton rdThickCrust;
        private System.Windows.Forms.RadioButton rdThinCrust;
        private System.Windows.Forms.GroupBox grbWhereToEat;
        private System.Windows.Forms.RadioButton rdbTakeOut;
        private System.Windows.Forms.RadioButton rdbEatIn;
        private System.Windows.Forms.GroupBox grbToppings;
        private System.Windows.Forms.CheckBox chkExtraChees;
        private System.Windows.Forms.CheckBox chkTomatos;
        private System.Windows.Forms.CheckBox chkMushrooms;
        private System.Windows.Forms.CheckBox chkGreenPeppers;
        private System.Windows.Forms.CheckBox chkOlvies;
        private System.Windows.Forms.CheckBox chkOnions;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox grPrice;
        private System.Windows.Forms.Label labPrice;
        private System.Windows.Forms.Label labPizzaSize;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labPizzaCrustType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labToppings;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labPizzaWhereToEat;
        private System.Windows.Forms.Label labTopping1;
        private System.Windows.Forms.Label labTopping;
    }
}

