def make_cloth():
    """Taylor-pattern cut shells. +Z up, negative Y forward, left = positive X."""
    import math
    from math import cos, sin, pi, exp
    def sat(t):
        return max(0., min(1., t))
    def smooth(t):
        t=sat(t)
        return t*t*(3.-2.*t)
    def blend(a,b,t):
        t=smooth(t)
        if t<=.0001:return {a:1.}
        if t>=.9999:return {b:1.}
        return {a:1.-t,b:t}
    def torso_w(z,x=0.):
        if z<1.025:return blend('Hips','Spine',(z-.988)/.037)
        if z<1.18:return blend('Spine','Chest',(z-1.065)/.115)
        return blend('Chest','UpperChest',(z-1.22)/.145)
    def grid(name,rows,mat,lapped=False,reverse=False,ends=False):
        # Each row holds pairs (position, influences).
        verts=[p for row in rows for p,w in row]
        weights=[w for row in rows for p,w in row]
        m=len(rows[0]);end=m if lapped else m-1
        faces=[(r*m+i,r*m+(i+1)%m,(r+1)*m+(i+1)%m,(r+1)*m+i)
               for r in range(len(rows)-1) for i in range(end)]
        if ends:
            faces.extend([tuple(reversed(range(m))),tuple(range((len(rows)-1)*m,len(rows)*m))])
        if reverse:faces=[f[::-1] for f in faces]
        surface(name,verts,faces,mat,weights)
    def sample(rows,z):
        if z<=rows[0][0]:return rows[0][1:]
        if z>=rows[-1][0]:return rows[-1][1:]
        for a,b in zip(rows,rows[1:]):
            if a[0]<=z<=b[0]:
                t=(z-a[0])/(b[0]-a[0])
                return tuple(x+(y-x)*t for x,y in zip(a[1:],b[1:]))
    def polar(n):return [i*2*pi/n for i in range(n)]

    # Bias-cut wrinkles start at stress points and die into the cloth. Each ridge
    # carries a narrower return and undercut, producing soft planar fabric folds.
    def wrinkle(z,angle,center,slope,where,span,width,height,bend=0):
        d=(angle-where+pi)%(2*pi)-pi
        if abs(d)>=span:return 0.
        lateral=d/span
        gate=(1-lateral*lateral)**1.3
        dist=(z-center-slope*lateral-bend*lateral*lateral)/width
        if abs(dist)>4.4:return 0.
        return height*gate*(exp(-dist*dist)-.60*exp(-((dist+1.24)/.82)**2))
    def cloth_relief(z,t,atlas):
        return sum(wrinkle(z,t,*f) for f in atlas)
    def subdiv(rows,step):
        zs=[]
        for row,nxt in zip(rows,rows[1:]):
            segments=max(1,math.ceil((nxt[0]-row[0])/step))
            zs.extend(row[0]+(nxt[0]-row[0])*i/segments for i in range(segments))
        return zs+[rows[-1][0]]
    jacket_folds=[
        (1.071,.055,-1.01,.71,.011,.019,-.012),(1.106,-.063,-2.12,.79,.012,.019,.011),
        (1.164,.085,-.49,.86,.016,.013,.019),(1.225,-.092,-2.72,.84,.015,.014,-.014),
        (1.089,.035,1.02,.81,.012,.017,.005),(1.073,-.042,2.16,.75,.012,.017,-.008),
        (1.273,-.102,.52,.71,.018,.013,.018),(1.316,.077,2.51,.86,.019,.012,.016),
        (1.366,-.037,-.48,.55,.011,.008),(1.372,.032,-2.57,.60,.010,.007)]
    trouser_folds=[
        (.284,.026,-1.69,1.38,.012,.016,-.018),(.314,-.034,.52,1.15,.013,.016,.011),
        (.345,-.021,-1.03,.95,.014,.013,-.008),(.387,.053,2.18,1.08,.016,.013,.009),
        (.432,-.052,-.75,1.22,.017,.013,.012),(.480,.035,1.35,1.27,.012,.018,-.018),
        (.504,-.038,1.80,1.42,.011,.018,.014),(.514,.021,-1.12,.97,.012,.012,-.011),
        (.552,-.049,-1.89,1.26,.011,.013,.008),(.601,.065,1.07,.81,.019,.009,.008),
        (.745,-.093,-1.89,1.19,.018,.015,.021),(.807,-.047,-1.53,1.15,.015,.017,-.011),
        (.785,.060,2.36,.84,.017,.016,-.010)]
    sleeve_folds=[
        (.947,-.024,-1.58,1.30,.008,.013,-.006),(.979,.037,.38,1.30,.010,.017,.009),
        (1.016,-.058,-1.03,1.31,.012,.015,-.016),(1.060,.028,1.98,1.28,.009,.014,.010),
        (1.102,-.034,-1.65,1.27,.011,.019,-.010),(1.122,.061,-.92,1.16,.012,.017,.015),
        (1.153,-.044,1.47,1.31,.010,.013,-.013),(1.181,-.065,-2.60,.94,.014,.014,-.010),
        (1.235,.081,-1.36,1.08,.016,.013,.014),(1.271,-.078,.74,1.12,.017,.014,.012),
        (1.352,.053,-.36,.90,.014,.008,-.008)]
    # Shell is nipped under the web belt with climbing diagonal bunches over the hips.
    # z, half width, front depth, back depth, fold amplitude.
    tr=[(.975,.159,.119,.115,.001),(.994,.163,.123,.122,.003),
        (1.015,.172,.127,.125,.005),(1.034,.176,.126,.127,.008),
        (1.053,.187,.139,.136,.012),(1.076,.186,.133,.131,.010),
        (1.104,.185,.134,.132,.006),(1.144,.190,.139,.135,.004),
        (1.200,.202,.142,.139,.003),(1.252,.215,.145,.139,.0035),
        (1.304,.219,.143,.139,.003),(1.35,.222,.135,.139,.0025),
        (1.392,.222,.121,.126,.002),(1.415,.208,.115,.115,.001),
        (1.434,.168,.100,.103,.001),(1.449,.119,.083,.083,.001),
        (1.459,.074,.068,.068,0.)]
    def torso_point(z,t,out=0):
        rx,rf,rb,a=sample(tr,z)
        wave=(.56*cos(9*t+z*8)+.28*sin(6*t-z*18)+.16*cos(13*t+z*14))
        t_shift=.025*sin(t*3+z*5)*sin(t*2)
        ang=t+t_shift
        zz=z+min(.010,2.4*a)*(sin(3*t+z*12)*.56+cos(2*t-z*17)*.44)
        dr=a*wave+out+cloth_relief(z,t,jacket_folds)
        # Long compression fan rising from the belt into the abdominal plastron.
        gate=sat((z-1.015)/.045)*sat((1.285-z)/.13)
        dr+=gate*(.007*cos(t*13+3.*sin(2*t)+13*(z-1.02))+.004*sin(t*8-z*10))
        ct,st=cos(ang),sin(ang)
        return ((rx+dr)*math.copysign(abs(ct)**.91,ct),
                ((rb if st>0 else rf)+dr)*math.copysign(abs(st)**.91,st),zz)
    def trp(z,t,out=0):
        return torso_point(z,t,out),torso_w(z)
    grid('Suit_01_Gathered_Jacket',[[trp(z,t) for t in polar(50)] for z in subdiv(tr,.010)],'Suit',True,ends=True)
    # The fly stays on the centerline even as the upper chest expands.
    def facing(name,t0,t1,heights,mat,offset=.0023):
        rows=[[trp(z,t0,offset),trp(z,(t0+t1)*.5,offset+.002),trp(z,t1,offset)] for z in heights]
        grid(name,rows,mat)
    heights=[z for z in subdiv(tr,.012) if z>=.994]
    facing('Suit_02_Storm_Placket',-pi/2-.095,-pi/2+.095,heights,'Suit',.0034)
    facing('Suit_03_Placket_Felled_Edge',-pi/2+.077,-pi/2+.095,heights,'Seam',.0048)
    for s,side in ((1,'Left'),(-1,'Right')):
        def mirrored(t):
            return t if s>0 else -pi-t
        # Raglan seam arcs from collar towards armpit. Thin, dyed tape.
        zs=[1.277,1.298,1.316,1.336,1.356,1.381,1.404,1.425,1.444,1.451]
        ts=[-.20,-.32,-.47,-.62,-.76,-.84,-.90,-.95,-.99,-1.01]
        seam=[[trp(z,mirrored(t+d),.0025) for d in (-.014,.014)] for z,t in zip(zs,ts)]
        grid('Suit_04_'+side+'_Raglan_Seam',seam,'Seam',reverse=s<0)

    # Loose gaiter gathers, large knee break and smooth quadriceps above.
    leg=[(.207,.049,.052,.003),(.229,.050,.053,.005),(.252,.054,.056,.008),
         (.273,.065,.066,.010),(.297,.070,.068,.009),(.322,.075,.074,.009),
         (.359,.076,.082,.007),(.392,.084,.085,.007),(.424,.070,.072,.007),
         (.451,.073,.075,.007),(.473,.076,.079,.008),(.491,.074,.081,.006),
         (.511,.076,.084,.004),(.541,.080,.088,.003),(.579,.095,.094,.003),
         (.628,.101,.101,.002),(.686,.105,.108,.0025),
         (.745,.106,.111,.003),(.794,.106,.116,.003),(.831,.107,.118,.002)]
    def legw(side,z):
        if z>.79:return blend(side+'UpperLeg','Hips',(z-.79)/.188)
        return blend(side+'LowerLeg',side+'UpperLeg',(z-.46)/.105)
    def leg_point(s,z,t,offset=0.):
        rx,ry,amp=sample(leg,z)
        # Inseam rises toward the seat, vanishing at the crotch saddle.
        xmid=.134-.018*sat((z-.47)/.36)-.011*sat((z-.72)/.10)
        zz=z+amp*(1.1*cos(t-.9*s)+.58*sin(2*t+z*15))
        relief=cloth_relief(z+.004*s,t,trouser_folds)
        xx=rx+relief+amp*(.68*sin(3*t+z*17)+.28*cos(6*t-z*23))+offset
        yy=ry+relief+amp*(.57*sin(5*t+z*17)+.25*cos(2*t-z*10))+offset
        cy=-.009*math.exp(-((z-.505)/.115)**2)
        ct,st=cos(t),sin(t)
        return (s*(xmid+xx*ct),cy+yy*st,zz)
    def leg_weights(side,z,x):
        main=legw(side,z)
        if z<=.76 or abs(x)>=.064:return main
        amount=smooth((z-.76)/.07)*smooth((.064-abs(x))/.062)
        for k in tuple(main): main[k]*=1.-amount
        for bone in ('LeftUpperLeg','RightUpperLeg'):
            main[bone]=main.get(bone,0.)+.15*amount
        main['Hips']=main.get('Hips',0.)+.70*amount
        return main
    def lp(s,side,z,t,offset=0):
        xyz=leg_point(s,z,t,offset);return xyz,leg_weights(side,z,xyz[0])
    n=42
    angles=[-pi+2*pi*i/n for i in range(n+1)]
    for s,side in ((1,'Left'),(-1,'Right')):
        rows=[[lp(s,side,z,t) for t in angles] for z in subdiv(leg,.010)]
        # At the fork split each medial seam point into front and back rise.
        for z,rx,rf,rb,morph in [(.862,.208,.135,.149,.40),(.905,.208,.139,.162,.83),
                                  (.944,.194,.138,.147,.985),(.978,.174,.126,.130,1.),
                                  (1.009,.161,.120,.123,1.)]:
            row=[]
            for t in angles:
                a=leg_point(s,.831,t)
                new=(s*rx*cos(t*.5),(rb if sin(t)>0 else rf)*sin(t*.5))
                x=a[0]*(1-morph)+new[0]*morph
                y=a[1]*(1-morph)+new[1]*morph
                h=z-.027*(1.-morph)*(1.-cos(t))*.5
                row.append(((x,y,h),leg_weights(side,z,x)))
            rows.append(row)
        grid('Suit_05_'+side+'_Trouser_Leg_and_Rise', rows, 'Suit',reverse=s<0)
        # Topstitched knee seam and broad woven outseam.
        for name,low,high in [('Knee_Seam',.527,.531),('Gather_Seam',.245,.249)]:
            radii=[-pi+2*pi*i/32 for i in range(32)]
            sec=[[(leg_point(s,z,t,.0016),legw(side,z)) for t in radii] for z in (low,high)]
            grid('Suit_06_'+side+'_'+name,sec,'Seam',True,reverse=s<0)
        line_z=subdiv(leg,.010)
        grid('Suit_07_'+side+'_Welt_Outseam',
             [[(leg_point(s,z,t,.002),legw(side,z)) for t in (-.027,.027)] for z in line_z],
             'Seam',reverse=s<0)

    # The storm fly continues below the waist belt into the rise seam.
    fly=[]
    for z,y,width in [(.839,-.056,.024),(.847,-.071,.036),(.862,-.091,.039),
                      (.882,-.112,.041),(.905,-.139,.041),(.944,-.139,.039),
                      (.978,-.128,.038),(1.003,-.127,.038)]:
        row=[]
        for dx in (-1.,-.86,.75,1.):
            x=dx*width*.50
            row.append(((x,y-.004-(.002 if abs(dx)<1 else 0),z),leg_weights('Left' if x>0 else 'Right',z,x)))
        fly.append(row)
    grid('Suit_07_Storm_Fly_Extension',fly,'Suit')
    # Natural shoulder cap, garment ease at the elbow, compressed cuff above glove.
    sleeve=[(.878,.041,.044,.001),(.896,.044,.046,.002),(.914,.048,.048,.003),
            (.932,.054,.053,.005),(.956,.059,.060,.006),(.985,.068,.072,.007),
            (1.017,.067,.073,.005),(1.047,.067,.071,.004),
            (1.069,.074,.078,.008),(1.091,.069,.074,.009),
            (1.109,.078,.079,.008),(1.133,.076,.082,.006),
            (1.158,.078,.082,.004),(1.194,.080,.083,.003),
            (1.246,.082,.084,.002),(1.302,.084,.089,.002),
            (1.35,.082,.088,.002),(1.379,.075,.082,.0015),
            (1.401,.064,.073,.001),(1.421,.042,.056,.0005),(1.435,.018,.027,0.)]
    def armw(side,z):
        if z>1.338:return blend(side+'UpperArm',side+'Shoulder',(z-1.34)/.115)
        return blend(side+'LowerArm',side+'UpperArm',(z-1.066)/.095)
    def arm_point(s,z,t,off=0):
        rx,ry,a=sample(sleeve,z)
        taper=.76+.24*smooth((z-.892)/.045)
        rx*=taper;ry*=taper
        if z<1.112:
            p=sat((z-.893)/.219)
            xc=.421-.079*p;yc=-.033+.028*p
        else:
            p=sat((z-1.112)/.284)
            xc=.342-.126*p;yc=-.005*(1-p)
        if z>1.378:xc-=.027*sat((z-1.378)/.057)
        dr=a*(.49*sin(t*3+z*18+s*.4)+.26*cos(t*6-z*23))+cloth_relief(z+.004*s,t,sleeve_folds)
        outer=max(0,cos(t))**3
        # Sharply rounded deltoid narrows at biceps insertion. Inner elbow crushes when bent.
        dr+=outer*(.007*exp(-((z-1.343)/.055)**2)-.009*exp(-((z-1.276)/.040)**2))
        dr-=.006*exp(-((z-1.112)/.027)**2)*max(0,-sin(t))**2
        ct,st=cos(t),sin(t)
        return (s*(xc+(rx+dr+off)*ct*.944),yc+(ry+dr+off)*st,
                z+(rx+dr+off)*ct*.329+a*(.92*sin(2*t+z*14)+.43*cos(t+z*11)))
    for s,side in ((1,'Left'),(-1,'Right')):
        rows=[[(arm_point(s,z,t),armw(side,z)) for t in polar(42)] for z in subdiv(sleeve,.008)]
        grid('Suit_08_'+side+'_Articulated_Sleeve',rows,'Suit',True,s<0,True)
        # Unobtrusive reinforcement on back of elbow with stitched contour.
        rings=[(1.045,.13),(1.063,.44),(1.09,.56),(1.12,.58),(1.15,.54),(1.175,.36),(1.184,.13)]
        rows=[]
        for z,span in rings:
            rows.append([(arm_point(s,z,1.25+span*j/4,.0038),armw(side,z)) for j in range(-4,5)])
        grid('Suit_09_'+side+'_Elbow_Patch',rows,'Suit',reverse=s<0)
        for edge in (-1,1):
            rows=[[(arm_point(s,z,1.25+edge*span+d,.0051),armw(side,z))
                   for d in (-.015,.015)] for z,span in rings]
            grid('Suit_10_'+side+'_Elbow_Welt_'+str(edge),rows,'Seam',reverse=s<0)
