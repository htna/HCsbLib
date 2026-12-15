#pragma warning disable CS0219 // The variable ____ is assigned but its value is never used

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HTLib2.Bioinfo
{
    public partial class Tinker_6_2_06
    {
        public partial class CalcEnergy
        {
            public partial class etor
            {
/// c                                                                           */
/// c                                                                           */
/// c     ###################################################                   */
/// c     ##  COPYRIGHT (C)  1993  by  Jay William Ponder  ##                   */
/// c     ##              All Rights Reserved              ##                   */
/// c     ###################################################                   */
/// c                                                                           */
/// c     ############################################################          */
/// c     ##                                                        ##          */
/// c     ##  subroutine kimprop  --  improper dihedral parameters  ##          */
/// c     ##                                                        ##          */
/// c     ############################################################          */
/// c                                                                           */
/// c                                                                           */
/// c     "kimprop" assigns potential parameters to each improper               */
/// c     dihedral in the structure and processes any changed values            */
/// c                                                                           */
/// c                                                                           */
/*        subroutine kimprop                                                    */  public static IEnumerable<(int a_idx, int b_idx, int c_idx, int d_idx, double Kpsi, double psi0)>
/*        implicit none                                                         */      kimprop
/*        include 'sizes.i'                                                     */      ( (int cls, int idx) a, (int cls, int idx) b, (int cls, int idx) c, (int cls, int idx) d
/*        include 'atmtyp.i'                                                    */      , Tinker.Prm.Improper improper )
/*        include 'atoms.i'                                                     */  {
/*        include 'couple.i'                                                    */      return kimprop
/*        include 'improp.i'                                                    */          ( a, b, c, d
/*        include 'inform.i'                                                    */          , improper.Kpsi, improper.psi0
/*        include 'iounit.i'                                                    */           );
/*        include 'keys.i'                                                      */  }
/*        include 'kiprop.i'                                                    */
/*        include 'potent.i'                                                    */
/*        integer i,j,k,ndi                                                     */  public static IEnumerable<(int a_idx, int b_idx, int c_idx, int d_idx, double Kpsi, double psi0)>
/*        integer ia,ib,ic,id                                                   */      kimprop
/*        integer ita,itb,itc,itd                                               */      ( (int cls, int idx) a, (int cls, int idx) b, (int cls, int idx) c, (int cls, int idx) d
/*        integer size,next                                                     */      , double Kpsi, double psi0
/*        real*8 tk,tv,symm                                                     */      )
/*        logical header,done                                                   */  {
/*        character*4 pa,pb,pc,pd                                               */
/*        character*12 zeros                                                    */
/*        character*16 blank,pti                                                */
/*        character*16 pt0,pt1                                                  */
/*        character*16 pt2,pt3                                                  */
/*        character*16 pt(6)                                                    */
/*        character*20 keyword                                                  */
/*        character*120 record                                                  */
/*        character*120 string                                                  */
/// c                                                                           */
/// c                                                                           */
/// c     process keywords containing improper dihedral parameters              */
/// c                                                                           */
/*        blank = '                '                                            */
/*        zeros = '000000000000'                                                */
/*        header = .true.                                                       */
/*        do i = 1, nkey                                                        */
/*           next = 1                                                           */
/*           record = keyline(i)                                                */
/*           call gettext (record,keyword,next)                                 */
/*           call upcase (keyword)                                              */
/*           if (keyword(1:9) .eq. 'IMPROPER ') then                            */
/*              ia = 0                                                          */
/*              ib = 0                                                          */
/*              ic = 0                                                          */
/*              id = 0                                                          */
/*              tk = 0.0d0                                                      */
/*              tv = 0.0d0                                                      */
/*              string = record(next:120)                                       */
/*              read (string,*,err=10,end=10)  ia,ib,ic,id,tk,tv                */
/*     10       continue                                                        */
/*              size = 4                                                        */
/*              call numeral (ia,pa,size)                                       */
/*              call numeral (ib,pb,size)                                       */
/*              call numeral (ic,pc,size)                                       */
/*              call numeral (id,pd,size)                                       */
/*              pti = pa//pb//pc//pd                                            */
/*              if (.not. silent) then                                          */
/*                 if (header) then                                             */
/*                    header = .false.                                          */
/*                    write (iout,20)                                           */
/*     20             format (/,' Additional Improper Dihedral',                */
/*       &                       ' Parameters :',                               */
/*       &                    //,5x,'Atom Classes',20x,'K(ID)',                 */
/*       &                       7x,'Angle',/)                                  */
/*                 end if                                                       */
/*                 write (iout,30)  ia,ib,ic,id,tk,tv                           */
/*     30          format (4x,4i4,10x,2f12.3)                                   */
/*              end if                                                          */
/*              do j = 1, maxndi                                                */
/*                 if (kdi(j).eq.blank .or. kdi(j).eq.pti) then                 */
/*                    kdi(j) = pti                                              */
/*                    dcon(j) = tk                                              */
/*                    tdi(j) = tv                                               */
/*                    goto 50                                                   */
/*                 end if                                                       */
/*              end do                                                          */
/*              write (iout,40)                                                 */
/*     40       format (/,' KIMPROP  --  Too many Improper Dihedral',           */
/*       &                 ' Parameters')                                       */
/*              abort = .true.                                                  */
/*     50       continue                                                        */
/*           end if                                                             */
/*        end do                                                                */
/// c                                                                           */
/// c     determine the total number of forcefield parameters                   */
/// c                                                                           */
/*        ndi = maxndi                                                          */
/*        do i = maxndi, 1, -1                                                  */
/*           if (kdi(i) .eq. blank)  ndi = i - 1                                */
/*        end do                                                                */
/// c                                                                           */
/// c     assign improper dihedral parameters for each improper angle;          */
/// c     multiple symmetrical parameters are given partial weights             */
/// c                                                                           */
/*        niprop = 0                                                            */
/*        if (ndi .ne. 0) then                                                  */
/*           do i = 1, n                                                        */
/*              if (n12(i) .eq. 3) then                                         */
/*                 ia = i                                                       */
/*                 ib = i12(1,i)                                                */
/*                 ic = i12(2,i)                                                */
/*                 id = i12(3,i)                                                */
/*                 ita = class(ia)                                              */
/*                 itb = class(ib)                                              */
/*                 itc = class(ic)                                              */
/*                 itd = class(id)                                              */
/*                 size = 4                                                     */
/*                 call numeral (ita,pa,size)                                   */
/*                 call numeral (itb,pb,size)                                   */
/*                 call numeral (itc,pc,size)                                   */
/*                 call numeral (itd,pd,size)                                   */
/*                 pt(1) = pa//pb//pc//pd                                       */
/*                 pt(2) = pa//pb//pd//pc                                       */
/*                 pt(3) = pa//pc//pb//pd                                       */
/*                 pt(4) = pa//pc//pd//pb                                       */
/*                 pt(5) = pa//pd//pb//pc                                       */
/*                 pt(6) = pa//pd//pc//pb                                       */
/*                 pt3 = pa//pb//zeros//zeros                                   */
/*                 pt2 = pa//pc//zeros//zeros                                   */
/*                 pt1 = pa//pd//zeros//zeros                                   */
/*                 pt0 = pa//zeros                                              */
/*                 symm = 1.0d0                                                 */      if( b.cls==c.cls && b.cls==d.cls && c.cls==d.cls )
/*                 if (pb.eq.pc .or. pb.eq.pd .or. pc.eq.pd)  symm = 2.0d0      */      {
/*                 if (pb.eq.pc .and. pb.eq.pd .and. pc.eq.pd)  symm = 6.0d0    */          double symm = 6.0;
/*                 done = .false.                                               */          yield return (a.idx, b.idx, c.idx, d.idx, Kpsi/symm, psi0);
/*                 do j = 1, ndi                                                */          yield return (a.idx, b.idx, d.idx, c.idx, Kpsi/symm, psi0);
/*                    if (kdi(j)(1:4) .eq. pa) then                             */          yield return (a.idx, c.idx, b.idx, d.idx, Kpsi/symm, psi0);
/*                       do k = 1, 6                                            */          yield return (a.idx, c.idx, d.idx, b.idx, Kpsi/symm, psi0);
/*                          if (kdi(j) .eq. pt(k)) then                         */          yield return (a.idx, d.idx, b.idx, c.idx, Kpsi/symm, psi0);
/*                             niprop = niprop + 1                              */          yield return (a.idx, d.idx, c.idx, b.idx, Kpsi/symm, psi0);
/*                             iiprop(1,niprop) = ia                            */      }
/*                             if (k .eq. 1) then                               */      else if( b.cls==c.cls )
/*                                iiprop(2,niprop) = ib                         */      {
/*                                iiprop(3,niprop) = ic                         */          double symm = 2.0;
/*                                iiprop(4,niprop) = id                         */          yield return (a.idx, b.idx, c.idx, d.idx, Kpsi/symm, psi0);
/*                             else if (k .eq. 2) then                          */          yield return (a.idx, c.idx, b.idx, d.idx, Kpsi/symm, psi0);
/*                                iiprop(2,niprop) = ib                         */      }
/*                                iiprop(3,niprop) = id                         */      else if( b.cls==d.cls )
/*                                iiprop(4,niprop) = ic                         */      {
/*                             else if (k .eq. 3) then                          */          double symm = 2.0;
/*                                iiprop(2,niprop) = ic                         */          yield return (a.idx, b.idx, c.idx, d.idx, Kpsi/symm, psi0);
/*                                iiprop(3,niprop) = ib                         */          yield return (a.idx, d.idx, c.idx, b.idx, Kpsi/symm, psi0);
/*                                iiprop(4,niprop) = id                         */      }
/*                             else if (k .eq. 4) then                          */      else if( c.cls==d.cls )
/*                                iiprop(2,niprop) = ic                         */      {
/*                                iiprop(3,niprop) = id                         */          double symm = 2.0;
/*                                iiprop(4,niprop) = ib                         */          yield return (a.idx, b.idx, c.idx, d.idx, Kpsi/symm, psi0);
/*                             else if (k .eq. 5) then                          */          yield return (a.idx, b.idx, d.idx, c.idx, Kpsi/symm, psi0);
/*                                iiprop(2,niprop) = id                         */      }
/*                                iiprop(3,niprop) = ib                         */      else
/*                                iiprop(4,niprop) = ic                         */      {
/*                             else if (k .eq. 6) then                          */          double symm = 1.0;
/*                                iiprop(2,niprop) = id                         */          yield return (a.idx, b.idx, c.idx, d.idx, Kpsi     , psi0);
/*                                iiprop(3,niprop) = ic                         */      }
/*                                iiprop(4,niprop) = ib                         */
/*                             end if                                           */
/*                             kprop(niprop) = dcon(j) / symm                   */
/*                             vprop(niprop) = tdi(j)                           */
/*                             done = .true.                                    */
/*                          end if                                              */
/*                       end do                                                 */
/*                    end if                                                    */
/*                 end do                                                       */
/*                 if (.not. done) then                                         */
/*                    do j = 1, ndi                                             */
/*                       if (kdi(j) .eq. pt1) then                              */
/*                          symm = 3.0d0                                        */
/*                          do k = 1, 3                                         */
/*                             niprop = niprop + 1                              */
/*                             iiprop(1,niprop) = ia                            */
/*                             if (k .eq. 1) then                               */
/*                                iiprop(2,niprop) = ib                         */
/*                                iiprop(3,niprop) = ic                         */
/*                                iiprop(4,niprop) = id                         */
/*                             else if (k .eq. 2) then                          */
/*                                iiprop(2,niprop) = ic                         */
/*                                iiprop(3,niprop) = id                         */
/*                                iiprop(4,niprop) = ib                         */
/*                             else if (k .eq. 3) then                          */
/*                                iiprop(2,niprop) = id                         */
/*                                iiprop(3,niprop) = ib                         */
/*                                iiprop(4,niprop) = ic                         */
/*                             end if                                           */
/*                             kprop(niprop) = dcon(j) / symm                   */
/*                             vprop(niprop) = tdi(j)                           */
/*                          end do                                              */
/*                          done = .true.                                       */
/*                       else if (kdi(j) .eq. pt2) then                         */
/*                          symm = 3.0d0                                        */
/*                          do k = 1, 3                                         */
/*                             niprop = niprop + 1                              */
/*                             iiprop(1,niprop) = ia                            */
/*                             if (k .eq. 1) then                               */
/*                                iiprop(2,niprop) = ib                         */
/*                                iiprop(3,niprop) = ic                         */
/*                                iiprop(4,niprop) = id                         */
/*                             else if (k .eq. 2) then                          */
/*                                iiprop(2,niprop) = ic                         */
/*                                iiprop(3,niprop) = id                         */
/*                                iiprop(4,niprop) = ib                         */
/*                             else if (k .eq. 3) then                          */
/*                                iiprop(2,niprop) = id                         */
/*                                iiprop(3,niprop) = ib                         */
/*                                iiprop(4,niprop) = ic                         */
/*                             end if                                           */
/*                             kprop(niprop) = dcon(j) / symm                   */
/*                             vprop(niprop) = tdi(j)                           */
/*                          end do                                              */
/*                          done = .true.                                       */
/*                       else if (kdi(j) .eq. pt3) then                         */
/*                          symm = 3.0d0                                        */
/*                          do k = 1, 3                                         */
/*                             niprop = niprop + 1                              */
/*                             iiprop(1,niprop) = ia                            */
/*                             if (k .eq. 1) then                               */
/*                                iiprop(2,niprop) = ib                         */
/*                                iiprop(3,niprop) = ic                         */
/*                                iiprop(4,niprop) = id                         */
/*                             else if (k .eq. 2) then                          */
/*                                iiprop(2,niprop) = ic                         */
/*                                iiprop(3,niprop) = id                         */
/*                                iiprop(4,niprop) = ib                         */
/*                             else if (k .eq. 3) then                          */
/*                                iiprop(2,niprop) = id                         */
/*                                iiprop(3,niprop) = ib                         */
/*                                iiprop(4,niprop) = ic                         */
/*                             end if                                           */
/*                             kprop(niprop) = dcon(j) / symm                   */
/*                             vprop(niprop) = tdi(j)                           */
/*                          end do                                              */
/*                          done = .true.                                       */
/*                       end if                                                 */
/*                    end do                                                    */
/*                 end if                                                       */
/*                 if (.not. done) then                                         */
/*                    do j = 1, ndi                                             */
/*                       if (kdi(j) .eq. pt0) then                              */
/*                          symm = 3.0d0                                        */
/*                          do k = 1, 3                                         */
/*                             niprop = niprop + 1                              */
/*                             iiprop(1,niprop) = ia                            */
/*                             if (k .eq. 1) then                               */
/*                                iiprop(2,niprop) = ib                         */
/*                                iiprop(3,niprop) = ic                         */
/*                                iiprop(4,niprop) = id                         */
/*                             else if (k .eq. 2) then                          */
/*                                iiprop(2,niprop) = ic                         */
/*                                iiprop(3,niprop) = id                         */
/*                                iiprop(4,niprop) = ib                         */
/*                             else if (k .eq. 3) then                          */
/*                                iiprop(2,niprop) = id                         */
/*                                iiprop(3,niprop) = ib                         */
/*                                iiprop(4,niprop) = ic                         */
/*                             end if                                           */
/*                             kprop(niprop) = dcon(j) / symm                   */
/*                             vprop(niprop) = tdi(j)                           */
/*                          end do                                              */
/*                       end if                                                 */
/*                    end do                                                    */
/*                 end if                                                       */
/*              end if                                                          */
/*           end do                                                             */
/*        end if                                                                */
/// c                                                                           */
/// c     turn off the improper dihedral potential if it is not used            */
/// c                                                                           */
/*        if (niprop .eq. 0)  use_improp = .false.                              */
/*        return                                                                */
/*        end                                                                   */  }
            }
        }
    }
}
