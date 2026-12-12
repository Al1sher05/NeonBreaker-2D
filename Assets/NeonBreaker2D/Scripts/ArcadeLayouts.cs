public static class ArcadeLayouts {
public static bool Has(int n,int r,int c){int rows=4+(n-1)/5;int x=System.Math.Abs(c-3);if(r>=rows)return false;if(n==1)return r<3;if(n==2)return r<4&&(r!=3||x<=1);if(n==3)return r<4&&(r!=3||x<=2);if(n==4)return r<4;if(n==5)return r<4;if(n<=10)return !(r==4&&(c+n)%4==0);if(n<=15)return !(r==5&&(c+n)%5==0);return true;}
public static int Health(int n,int r,int c){if(n>=9&&r==4+(n-1)/5-1&&c>0&&c<6&&((c+n)%3==0||n>=17&&c%2==1))return -1;if(n>=17&&r==3&&c%3==0)return -1;if(n>=13&&(r*7+c+n)%4==0)return 3;if(n>=5&&(r*7+c+n)%5<1+(n-5)/5)return 2;return 1;}
}